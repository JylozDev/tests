namespace DevToDev.Analytics.Internal.Core;

internal static class AnalyticsPlatformFactory
{

	public static IPlatformAnalytics CreateAnalytics() { }

	private static IPlatformAnalytics CreateAndroidAnalytics() { }

	private static IPlatformAnalytics CreateIOSAnalytics() { }

	private static IPlatformAnalytics CreateOSXAnalytics() { }

	private static IPlatformAnalytics CreateWebGLAnalytics() { }

	private static IPlatformAnalytics CreateWindowsAnalytics() { }

	private static IPlatformAnalytics CreateWSAAnalytics() { }

}

