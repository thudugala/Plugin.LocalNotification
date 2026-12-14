using Android.Content;
using Plugin.LocalNotification.Core.Models;
using Plugin.LocalNotification.Core.Platforms.Android;
using Application = Android.App.Application;

namespace Plugin.LocalNotification.Platforms;

/// <summary>
///
/// </summary>
internal class NotificationRepository
{
    private static readonly Lazy<NotificationRepository> MySingleton =
        new(() => new NotificationRepository(), LazyThreadSafetyMode.PublicationOnly);

    private static readonly object Locker = new();

    /// <summary>
    ///
    /// </summary>
    internal static NotificationRepository Current => MySingleton.Value;

    /// <summary>
    ///
    /// </summary>
    private const string PendingListKey = "PendingList";

    /// <summary>
    ///
    /// </summary>
    private const string DeliveredListKey = "DeliveredList";

    /// <summary>
    ///
    /// </summary>
    /// <returns></returns>
    private static ISharedPreferences? GetSharedPreferences()
    {
        const string sharedName = "plugin.LocalNotification." + nameof(NotificationRepository);
        return Application.Context.GetSharedPreferences(sharedName, FileCreationMode.Private);
    }

    /// <summary>
    ///
    /// </summary>
    /// <param name="notificationIdList"></param>
    internal static void RemoveByPendingIdList(params int[] notificationIdList)
    {
        lock (Locker)
        {
            var itemList = NotificationRepository.GetPendingList();
            _ = itemList.RemoveAll(r => notificationIdList.Contains(r.NotificationId));
            SetPendingList(itemList);
        }
    }

    /// <summary>
    ///
    /// </summary>
    /// <param name="request"></param>
    internal static void AddPendingRequest(NotificationRequest request)
    {
        lock (Locker)
        {
            var itemList = NotificationRepository.GetPendingList();
            _ = itemList.RemoveAll(r => request.NotificationId == r.NotificationId);
            _ = itemList.RemoveAll(r =>
                r.Schedule.NotifyTime.HasValue &&
                r.Schedule.Android.IsValidNotifyTime(DateTimeOffset.Now, r.Schedule.NotifyTime) == false);
            itemList.Add(request);
            SetPendingList(itemList);
        }
    }

    /// <summary>
    ///
    /// </summary>
    /// <param name="request"></param>
    internal static void AddDeliveredRequest(NotificationRequest request)
    {
        lock (Locker)
        {
            var itemList = NotificationRepository.GetDeliveredList();
            _ = itemList.RemoveAll(r => request.NotificationId == r.NotificationId);
            itemList.Add(request);
            SetDeliveredList(itemList);
        }
    }

    /// <summary>
    ///
    /// </summary>
    internal static void RemoveDeliveredList() => SetDeliveredList(null);

    /// <summary>
    ///
    /// </summary>
    internal static void RemovePendingList() => SetPendingList(null);

    /// <summary>
    ///
    /// </summary>
    /// <param name="notificationIdList"></param>
    internal static void RemoveByDeliveredIdList(params int[] notificationIdList)
    {
        lock (Locker)
        {
            var itemList = NotificationRepository.GetDeliveredList();
            _ = itemList.RemoveAll(r => notificationIdList.Contains(r.NotificationId));
            SetDeliveredList(itemList);
        }
    }

    /// <summary>
    ///
    /// </summary>
    /// <returns></returns>
    internal static List<NotificationRequest> GetPendingList()
    {
        var itemList = GetList(PendingListKey);
        return itemList;
    }

    private static void SetPendingList(List<NotificationRequest>? list) => SetList(PendingListKey, list);

    /// <summary>
    ///
    /// </summary>
    /// <returns></returns>
    internal static List<NotificationRequest> GetDeliveredList()
    {
        var itemList = GetList(DeliveredListKey);
        return itemList;
    }

    private static void SetDeliveredList(List<NotificationRequest>? list) => SetList(DeliveredListKey, list);

    private static List<NotificationRequest> GetList(string key)
    {
        lock (Locker)
        {
            using var sharedPreferences = GetSharedPreferences();
            var jsonText = sharedPreferences?.GetString(key, string.Empty);
            return string.IsNullOrWhiteSpace(jsonText)
                ? []
                : LocalNotificationCenter.GetRequestList(jsonText);
        }
    }

    private static void SetList(string key, List<NotificationRequest>? list)
    {
        lock (Locker)
        {
            using var sharedPreferences = GetSharedPreferences();
            using var editor = sharedPreferences?.Edit();
            var jsonText = string.Empty;
            if (list != null && list.Count != 0)
            {
                jsonText = LocalNotificationCenter.GetRequestListSerialize(list);
            }
            _ = (editor?.PutString(key, jsonText));
            editor?.Apply();
        }
    }
}