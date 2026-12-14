using Plugin.LocalNotification.Core.Models;
using Plugin.LocalNotification.Core.Models.AndroidOption;
using Plugin.LocalNotification.Core.Models.AppleOption;
using System.Text.Json.Serialization;

namespace Plugin.LocalNotification.Json;

/// <summary>
/// A <see cref="NotificationRequest"/> as it is saved: the same JSON, with every enum read and written as an <c>int</c>.
/// </summary>
/// <remarks>
/// System.Text.Json needs its own generic code for every enum type, and Android has no ahead-of-time version of it, so
/// the device would compile it when the first notification is read or saved. The types below wrap the ones that have an
/// enum property, in the same property order.
/// </remarks>
internal sealed class SavedNotificationRequest(NotificationRequest request)
{
    public SavedNotificationRequest() : this(new NotificationRequest())
    {
    }

    internal NotificationRequest Request { get; } = request;

    public int BadgeNumber { get => Request.BadgeNumber; set => Request.BadgeNumber = value; }
    public int CategoryType { get => (int)Request.CategoryType; set => Request.CategoryType = (NotificationCategoryType)value; }
    public string Description { get => Request.Description; set => Request.Description = value; }
    public string Group { get => Request.Group; set => Request.Group = value; }
    public NotificationImage Image { get => Request.Image; set => Request.Image = value; }
    public SavedAndroidOptions? Android { get => Request.Android is null ? null : new(Request.Android); set => Request.Android = value?.Options!; }
    public SavedAppleOptions? Apple { get => Request.Apple is null ? null : new(Request.Apple); set => Request.Apple = value?.Options!; }
    public int NotificationId { get => Request.NotificationId; set => Request.NotificationId = value; }
    public string ReturningData { get => Request.ReturningData; set => Request.ReturningData = value; }
    public SavedSchedule? Schedule { get => Request.Schedule is null ? null : new(Request.Schedule); set => Request.Schedule = value?.Schedule!; }
    public SavedGeofence? Geofence { get => Request.Geofence is null ? null : new(Request.Geofence); set => Request.Geofence = value?.Geofence!; }
    public bool Silent { get => Request.Silent; set => Request.Silent = value; }
    public string Sound { get => Request.Sound; set => Request.Sound = value; }
    public string Subtitle { get => Request.Subtitle; set => Request.Subtitle = value; }
    public string Title { get => Request.Title; set => Request.Title = value; }
}

/// <inheritdoc cref="SavedNotificationRequest"/>
internal sealed class SavedAndroidOptions(AndroidOptions options)
{
    public SavedAndroidOptions() : this(new AndroidOptions())
    {
    }

    internal AndroidOptions Options { get; } = options;

    public bool AutoCancel { get => Options.AutoCancel; set => Options.AutoCancel = value; }
    public string ChannelId { get => Options.ChannelId; set => Options.ChannelId = value; }
    public AndroidColor Color { get => Options.Color; set => Options.Color = value; }
    public AndroidIcon IconLargeName { get => Options.IconLargeName; set => Options.IconLargeName = value; }
    public AndroidIcon IconSmallName { get => Options.IconSmallName; set => Options.IconSmallName = value; }
    public bool IsGroupSummary { get => Options.IsGroupSummary; set => Options.IsGroupSummary = value; }
    public AndroidLaunch? LaunchApp { get => Options.LaunchApp; set => Options.LaunchApp = value; }
    public bool LaunchAppWhenTapped { get => Options.LaunchAppWhenTapped; set => Options.LaunchAppWhenTapped = value; }
    public int? LedColor { get => Options.LedColor; set => Options.LedColor = value; }
    public bool Ongoing { get => Options.Ongoing; set => Options.Ongoing = value; }
    public int PendingIntentFlags { get => (int)Options.PendingIntentFlags; set => Options.PendingIntentFlags = (AndroidPendingIntentFlags)value; }
    public int Priority { get => (int)Options.Priority; set => Options.Priority = (AndroidPriority)value; }
    public AndroidProgressBar? ProgressBar { get => Options.ProgressBar; set => Options.ProgressBar = value; }
    public TimeSpan? TimeoutAfter { get => Options.TimeoutAfter; set => Options.TimeoutAfter = value; }
    public long[] VibrationPattern { get => Options.VibrationPattern; set => Options.VibrationPattern = value; }
    public int VisibilityType { get => (int)Options.VisibilityType; set => Options.VisibilityType = (AndroidVisibilityType)value; }
    public DateTimeOffset? When { get => Options.When; set => Options.When = value; }
    public AndroidStyleBase? Style { get => Options.Style; set => Options.Style = value; }
    public bool UsesChronometer { get => Options.UsesChronometer; set => Options.UsesChronometer = value; }
    public bool ChronometerCountDown { get => Options.ChronometerCountDown; set => Options.ChronometerCountDown = value; }
    public bool Colorized { get => Options.Colorized; set => Options.Colorized = value; }
    public string? Tag { get => Options.Tag; set => Options.Tag = value; }
    public int AudioAttributeUsage { get => (int)Options.AudioAttributeUsage; set => Options.AudioAttributeUsage = (AndroidAudioAttributeUsage)value; }
    public int? LedOnMs { get => Options.LedOnMs; set => Options.LedOnMs = value; }
    public int? LedOffMs { get => Options.LedOffMs; set => Options.LedOffMs = value; }
    public string? Ticker { get => Options.Ticker; set => Options.Ticker = value; }
    public bool OnlyAlertOnce { get => Options.OnlyAlertOnce; set => Options.OnlyAlertOnce = value; }
    public string? SubText { get => Options.SubText; set => Options.SubText = value; }
    public string? ShortcutId { get => Options.ShortcutId; set => Options.ShortcutId = value; }
}

/// <inheritdoc cref="SavedNotificationRequest"/>
internal sealed class SavedAppleOptions(AppleOptions options)
{
    public SavedAppleOptions() : this(new AppleOptions())
    {
    }

    internal AppleOptions Options { get; } = options;

    public bool HideForegroundAlert { get => Options.HideForegroundAlert; set => Options.HideForegroundAlert = value; }
    public bool PlayForegroundSound { get => Options.PlayForegroundSound; set => Options.PlayForegroundSound = value; }
    public bool PresentAsBanner { get => Options.PresentAsBanner; set => Options.PresentAsBanner = value; }
    public bool ShowInNotificationCenter { get => Options.ShowInNotificationCenter; set => Options.ShowInNotificationCenter = value; }
    public bool ApplyBadgeValue { get => Options.ApplyBadgeValue; set => Options.ApplyBadgeValue = value; }
    public int Priority { get => (int)Options.Priority; set => Options.Priority = (ApplePriority)value; }

    [JsonNumberHandling(JsonNumberHandling.AllowNamedFloatingPointLiterals)]
    public double RelevanceScore { get => Options.RelevanceScore; set => Options.RelevanceScore = value; }

    public string SummaryArgument { get => Options.SummaryArgument; set => Options.SummaryArgument = value; }
    public int SummaryArgumentCount { get => Options.SummaryArgumentCount; set => Options.SummaryArgumentCount = value; }

    [JsonNumberHandling(JsonNumberHandling.AllowNamedFloatingPointLiterals)]
    public float? CriticalSoundVolume { get => Options.CriticalSoundVolume; set => Options.CriticalSoundVolume = value; }

    public bool? HideThumbnail { get => Options.HideThumbnail; set => Options.HideThumbnail = value; }
    public AppleAttachmentThumbnailClippingRect? ThumbnailClippingRect { get => Options.ThumbnailClippingRect; set => Options.ThumbnailClippingRect = value; }
}

/// <inheritdoc cref="SavedNotificationRequest"/>
internal sealed class SavedSchedule(NotificationRequestSchedule schedule)
{
    public SavedSchedule() : this(new NotificationRequestSchedule())
    {
    }

    internal NotificationRequestSchedule Schedule { get; } = schedule;

    public SavedAndroidScheduleOptions? Android { get => Schedule.Android is null ? null : new(Schedule.Android); set => Schedule.Android = value?.Options!; }
    public DateTimeOffset? NotifyAutoCancelTime { get => Schedule.NotifyAutoCancelTime; set => Schedule.NotifyAutoCancelTime = value; }
    public TimeSpan? NotifyRepeatInterval { get => Schedule.NotifyRepeatInterval; set => Schedule.NotifyRepeatInterval = value; }
    public DateTimeOffset? NotifyTime { get => Schedule.NotifyTime; set => Schedule.NotifyTime = value; }
    public int RepeatType { get => (int)Schedule.RepeatType; set => Schedule.RepeatType = (NotificationRepeat)value; }
}

/// <inheritdoc cref="SavedNotificationRequest"/>
internal sealed class SavedAndroidScheduleOptions(AndroidScheduleOptions options)
{
    public SavedAndroidScheduleOptions() : this(new AndroidScheduleOptions())
    {
    }

    internal AndroidScheduleOptions Options { get; } = options;

    public int AlarmType { get => (int)Options.AlarmType; set => Options.AlarmType = (AndroidAlarmType)value; }
    public int ScheduleMode { get => (int)Options.ScheduleMode; set => Options.ScheduleMode = (AndroidScheduleMode)value; }
    public TimeSpan AllowedDelay { get => Options.AllowedDelay; set => Options.AllowedDelay = value; }
}

/// <inheritdoc cref="SavedNotificationRequest"/>
internal sealed class SavedGeofence(NotificationRequestGeofence geofence)
{
    public SavedGeofence() : this(new NotificationRequestGeofence())
    {
    }

    internal NotificationRequestGeofence Geofence { get; } = geofence;

    public int NotifyOn { get => (int)Geofence.NotifyOn; set => Geofence.NotifyOn = (NotificationRequestGeofence.GeofenceNotifyOn)value; }
    public AndroidGeofenceOptions Android { get => Geofence.Android; set => Geofence.Android = value; }
    public AppleGeofenceOptions Apple { get => Geofence.Apple; set => Geofence.Apple = value; }
    public NotificationRequestGeofence.Position Center { get => Geofence.Center; set => Geofence.Center = value; }

    [JsonNumberHandling(JsonNumberHandling.AllowNamedFloatingPointLiterals)]
    public double RadiusInMeters { get => Geofence.RadiusInMeters; set => Geofence.RadiusInMeters = value; }

    public bool IsGeofence => Geofence.IsGeofence;
}
