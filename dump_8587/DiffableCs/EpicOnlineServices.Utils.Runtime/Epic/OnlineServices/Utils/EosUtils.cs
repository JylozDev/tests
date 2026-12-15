namespace Epic.OnlineServices.Utils;

public static class EosUtils
{

	public static void AddNotification(ref ulong notificationId, Func<UInt64> subscribeAction) { }

	public static IEosPlatformInterfaceProvider GetPlatformInterfaceProvider() { }

	public static void RemoveNotification(ref ulong notificationId, Action<UInt64> unsubscribeAction) { }

}

