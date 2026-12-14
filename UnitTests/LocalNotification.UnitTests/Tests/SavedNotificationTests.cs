using Plugin.LocalNotification.Core.Models;
using Plugin.LocalNotification.Core.Models.AndroidOption;
using Plugin.LocalNotification.Core.Models.AppleOption;
using System.Linq;
using System.Reflection;
using System.Text.Json.Serialization.Metadata;

namespace Plugin.LocalNotification.UnitTests.Tests;

/// <summary>
/// Unit tests for the JSON a notification is saved as: pending notifications outlive an update of the app, so a new
/// version has to read what an older one saved.
/// </summary>
public class SavedNotificationTests
{
    /// <summary>
    /// What version 14.2.0 saved for <see cref="CreateRequestWithEveryEnumChanged"/>.
    /// </summary>
    private const string SavedByVersion1420 = """{"BadgeNumber":0,"CategoryType":3,"Description":"Description","Group":"","Image":{"Binary":"","FilePath":"","HasValue":false,"ResourceName":""},"Android":{"AutoCancel":true,"ChannelId":"Plugin.LocalNotification.GENERAL","Color":{"Argb":null,"ResourceName":""},"IconLargeName":{"ResourceName":"","Type":"drawable"},"IconSmallName":{"ResourceName":"","Type":"drawable"},"IsGroupSummary":false,"LaunchApp":null,"LaunchAppWhenTapped":true,"LedColor":null,"Ongoing":false,"PendingIntentFlags":201326592,"Priority":-2,"ProgressBar":null,"TimeoutAfter":null,"VibrationPattern":[],"VisibilityType":2,"When":null,"Style":null,"UsesChronometer":false,"ChronometerCountDown":false,"Colorized":false,"Tag":null,"AudioAttributeUsage":4,"LedOnMs":null,"LedOffMs":null,"Ticker":null,"OnlyAlertOnce":false,"SubText":null,"ShortcutId":null},"Apple":{"HideForegroundAlert":false,"PlayForegroundSound":true,"PresentAsBanner":true,"ShowInNotificationCenter":true,"ApplyBadgeValue":true,"Priority":2,"RelevanceScore":0,"SummaryArgument":"","SummaryArgumentCount":0,"CriticalSoundVolume":null,"HideThumbnail":null,"ThumbnailClippingRect":null},"NotificationId":210,"ReturningData":"","Schedule":{"Android":{"AlarmType":2,"ScheduleMode":5,"AllowedDelay":"00:01:00"},"NotifyAutoCancelTime":null,"NotifyRepeatInterval":null,"NotifyTime":"2027-01-02T03:04:05+01:00","RepeatType":2},"Geofence":{"NotifyOn":3,"Android":{"ExpirationDurationInMilliseconds":-1,"LoiteringDelayMilliseconds":0,"ResponsivenessMilliseconds":0},"Apple":{"Repeats":false},"Center":{"Latitude":"NaN","Longitude":"NaN","IsPositionSet":false},"RadiusInMeters":5,"IsGeofence":false},"Silent":false,"Sound":"","Subtitle":"","Title":"Title"}""";

    /// <summary>
    /// Tests that the saved JSON is the one older versions wrote.
    /// </summary>
    [Fact]
    public void Serialize_ShouldKeepTheSavedFormat()
    {
        // Arrange
        var serializer = new NotificationSerializer();

        // Act
        var json = serializer.Serialize(CreateRequestWithEveryEnumChanged());

        // Assert
        json.Should().Be(SavedByVersion1420);
    }

    /// <summary>
    /// Tests that every enum value an older version saved is read back.
    /// </summary>
    [Fact]
    public void Deserialize_ShouldReadWhatAnOlderVersionSaved()
    {
        // Arrange
        var serializer = new NotificationSerializer();

        // Act
        var request = serializer.Deserialize<NotificationRequest>(SavedByVersion1420);

        // Assert
        request.Should().BeEquivalentTo(CreateRequestWithEveryEnumChanged());
    }

    /// <summary>
    /// Tests that no enum is saved as itself, see the remarks of <see cref="SavedNotificationRequest"/>.
    /// </summary>
    [Fact]
    public void SavedTypes_ShouldNotHaveAnEnumProperty()
    {
        // Act
        var enumProperties = GetSavedTypes()
            .SelectMany(saved => saved.TypeInfo.Properties
                .Where(property => (Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType).IsEnum)
                .Select(property => $"{saved.TypeInfo.Type.Name}.{property.Name}"));

        // Assert
        enumProperties.Should().BeEmpty();
    }

    /// <summary>
    /// Tests that a property that is added to a notification is also added to the type it is saved through.
    /// </summary>
    [Fact]
    public void SavedTypes_ShouldHaveEveryPropertyOfTheirModel()
    {
        // Arrange
        var savedTypes = GetSavedTypes();

        // Act
        var differences = savedTypes
            .Where(saved => !saved.TypeInfo.Properties.Select(property => property.Name).SequenceEqual(GetModelProperties(saved.ModelType).Select(property => property.Name)))
            .Select(saved => saved.TypeInfo.Type.Name);

        // Assert
        savedTypes.Should().HaveCountGreaterThanOrEqualTo(14);
        differences.Should().BeEmpty();
    }

    /// <summary>
    /// Tests that every property of a notification, also one that is added later, comes back with its value.
    /// </summary>
    [Fact]
    public void Properties_ShouldSurviveARoundTrip()
    {
        // Arrange
        var serializer = new NotificationSerializer();
        var properties = FindValueProperties(new NotificationRequest(), []);

        // Act
        var lostProperties = properties
            .Where(path =>
            {
                var original = new NotificationRequest();
                var target = GetValue(original, path[..^1])!;
                var otherValue = CreateOtherValue(path[^1].PropertyType, path[^1].GetValue(target));
                path[^1].SetValue(target, otherValue);

                var read = serializer.Deserialize<NotificationRequest>(serializer.Serialize(original))!;

                return !System.Text.Json.JsonSerializer.Serialize(otherValue).Equals(System.Text.Json.JsonSerializer.Serialize(GetValue(read, path)));
            })
            .Select(path => string.Join('.', path.Select(property => property.Name)));

        // Assert
        properties.Should().HaveCountGreaterThanOrEqualTo(60);
        lostProperties.Should().BeEmpty();
    }

    /// <summary>
    /// The types a notification is saved through, each with the model type it stands for.
    /// </summary>
    private static List<(Type ModelType, JsonTypeInfo TypeInfo)> GetSavedTypes()
    {
        var context = new NotificationJsonContext();
        var savedTypes = new List<(Type ModelType, JsonTypeInfo TypeInfo)>();
        var typesToVisit = new Queue<(Type ModelType, Type SavedType)>([(typeof(NotificationRequest), typeof(SavedNotificationRequest))]);
        while (typesToVisit.TryDequeue(out var types))
        {
            var typeInfo = context.GetTypeInfo(types.SavedType);
            if (typeInfo is null || typeInfo.Kind != JsonTypeInfoKind.Object || savedTypes.Any(saved => saved.TypeInfo.Type == types.SavedType))
            {
                continue;
            }

            savedTypes.Add((types.ModelType, typeInfo));
            foreach (var property in GetModelProperties(types.ModelType))
            {
                var savedProperty = typeInfo.Properties.FirstOrDefault(saved => saved.Name == property.Name);
                if (savedProperty is not null)
                {
                    typesToVisit.Enqueue((property.PropertyType, savedProperty.PropertyType));
                }
            }
        }

        return savedTypes;
    }

    private static IEnumerable<PropertyInfo> GetModelProperties(Type type)
    {
        return type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
    }

    private static List<PropertyInfo[]> FindValueProperties(object target, PropertyInfo[] path)
    {
        var valueProperties = new List<PropertyInfo[]>();
        foreach (var property in GetModelProperties(target.GetType()).Where(property => property.CanWrite))
        {
            if (CreateOtherValue(property.PropertyType, property.GetValue(target)) is not null)
            {
                valueProperties.Add([.. path, property]);
            }
            else if (property.GetValue(target) is { } nested)
            {
                valueProperties.AddRange(FindValueProperties(nested, [.. path, property]));
            }
        }

        return valueProperties;
    }

    /// <summary>
    /// A value that is not <paramref name="value"/>, or null for the types with properties of their own.
    /// </summary>
    private static object? CreateOtherValue(Type propertyType, object? value)
    {
        var type = Nullable.GetUnderlyingType(propertyType) ?? propertyType;
        return type switch
        {
            _ when type.IsEnum => Enum.GetValues(type).Cast<object>().First(other => !other.Equals(value)),
            _ when type == typeof(string) => "other",
            _ when type == typeof(bool) => value is not true,
            _ when type == typeof(int) => 7,
            _ when type == typeof(long) => 7L,
            _ when type == typeof(float) => 0.25f,
            _ when type == typeof(double) => 0.25,
            _ when type == typeof(TimeSpan) => TimeSpan.FromSeconds(7),
            _ when type == typeof(DateTimeOffset) => new DateTimeOffset(2027, 1, 2, 3, 4, 5, TimeSpan.FromHours(1)),
            _ when type == typeof(byte[]) => new byte[] { 7 },
            _ when type == typeof(long[]) => new long[] { 7 },
            _ when type.Assembly == typeof(NotificationRequest).Assembly => null,
            _ => throw new NotSupportedException($"Add a value for {type}."),
        };
    }

    private static object? GetValue(object target, PropertyInfo[] path)
    {
        return path.Aggregate((object?)target, (value, property) => property.GetValue(value));
    }

    private static NotificationRequest CreateRequestWithEveryEnumChanged()
    {
        return new NotificationRequest
        {
            NotificationId = 210,
            Title = "Title",
            Description = "Description",
            CategoryType = NotificationCategoryType.Reminder,
            Android =
            {
                PendingIntentFlags = AndroidPendingIntentFlags.Immutable | AndroidPendingIntentFlags.UpdateCurrent,
                Priority = AndroidPriority.Min,
                VisibilityType = AndroidVisibilityType.Secret,
                AudioAttributeUsage = AndroidAudioAttributeUsage.Alarm,
            },
            Apple =
            {
                Priority = ApplePriority.TimeSensitive,
            },
            Schedule =
            {
                NotifyTime = new DateTimeOffset(2027, 1, 2, 3, 4, 5, TimeSpan.FromHours(1)),
                RepeatType = NotificationRepeat.Weekly,
                Android =
                {
                    AlarmType = AndroidAlarmType.ElapsedRealtime,
                    ScheduleMode = AndroidScheduleMode.AlarmClock,
                },
            },
            Geofence =
            {
                NotifyOn = NotificationRequestGeofence.GeofenceNotifyOn.OnEntry | NotificationRequestGeofence.GeofenceNotifyOn.OnExit,
            },
        };
    }
}
