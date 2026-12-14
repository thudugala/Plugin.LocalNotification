using Plugin.LocalNotification.Core.Models;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Plugin.LocalNotification.Json;

/// <inheritdoc />
internal class NotificationSerializer : INotificationSerializer
{
    private readonly NotificationJsonContext _context = new ();

    /// <inheritdoc />
    public virtual TValue? Deserialize<TValue>(string json)
    {
        if (typeof(TValue) == typeof(NotificationRequest))
        {
            return (TValue?)(object?)JsonSerializer.Deserialize(json, _context.SavedNotificationRequest)?.Request;
        }

        if (typeof(TValue) == typeof(List<NotificationRequest>))
        {
            return (TValue?)(object?)JsonSerializer.Deserialize(json, _context.ListSavedNotificationRequest)?.ConvertAll(saved => saved.Request);
        }

        return _context.GetTypeInfo(typeof(TValue)) is not JsonTypeInfo<TValue> jsonTypeInfo
            ? throw new InvalidOperationException($"Type information for {typeof(TValue).FullName} is not available.")
            : JsonSerializer.Deserialize<TValue>(json, jsonTypeInfo);
    }

    /// <inheritdoc />
    public virtual string Serialize<TValue>(TValue value)
    {
        if (value is NotificationRequest request)
        {
            return JsonSerializer.Serialize(new SavedNotificationRequest(request), _context.SavedNotificationRequest);
        }

        if (value is List<NotificationRequest> requestList)
        {
            return JsonSerializer.Serialize(requestList.ConvertAll(request => new SavedNotificationRequest(request)), _context.ListSavedNotificationRequest);
        }

        var jsonTypeInfo = _context.GetTypeInfo(typeof(TValue));
        return jsonTypeInfo is null
            ? throw new InvalidOperationException($"Type information for {typeof(TValue).FullName} is not available.")
            : JsonSerializer.Serialize(value, jsonTypeInfo);
    }
}