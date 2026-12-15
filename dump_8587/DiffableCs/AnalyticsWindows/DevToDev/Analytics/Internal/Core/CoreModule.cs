namespace DevToDev.Analytics.Internal.Core;

internal static class CoreModule
{
	private static IPlatformAnalytics analytics; //Field offset: 0x0
	private static IPlatformUserCard userCard; //Field offset: 0x8

	public static IPlatformAnalytics AnalyticsProxy
	{
		 get { } //Length: 371
	}

	public static IPlatformUserCard UserCardProxy
	{
		 get { } //Length: 154
	}

	public static IPlatformAnalytics get_AnalyticsProxy() { }

	public static IPlatformUserCard get_UserCardProxy() { }

}

