namespace DevToDev.Analytics.ABTest;

internal static class AppConfigManager
{
	private static readonly IGenericStorage configStorage; //Field offset: 0x0
	private const string DefaultAPP_CONFIG_FILE_NAME = "appData.json"; //Field offset: 0x0

	private static AppConfigManager() { }

	public static void ChangeUserCounting(bool userCounting) { }

	public static AppConfigRecord Load() { }

	public static void Save(AppConfigRecord record) { }

}

