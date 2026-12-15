namespace DevToDev.Analytics.ABTest;

internal static class RemoteConfigManager
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, Boolean> <>9__14_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <ChangeCountingType>b__14_0(string user) { }

	}

	private static readonly IGenericStorage configStorage; //Field offset: 0x0
	private const string ACTIVE_PREFIX = "DTD_Active_"; //Field offset: 0x0
	private const string TEST_SUFFIX = "_test"; //Field offset: 0x0
	private const string FILE_TYPE = ".json"; //Field offset: 0x0
	private static RemoteConfigRecord cachedRemoteConfigRecord; //Field offset: 0x8

	private static RemoteConfigManager() { }

	private static string ActiveMainFileName(string userId) { }

	private static string ActiveTestFileName(string userId) { }

	public static void ApplyConfig(string userId) { }

	private static void ApplyMain(RemoteConfigRecord record) { }

	private static void ApplyTest(RemoteConfigRecord record) { }

	public static void ChangeCountingType(bool userCounting) { }

	public static void DeleteActiveConfig(string userId) { }

	public static void DeleteTestExperimentFile(string userId) { }

	public static void InactivateConfig(string userId) { }

	private static void InactivateOne(string folderPath, string activeName, string newName) { }

	public static void LoadActiveConfig(string userId) { }

	public static void LoadUserConfig(string userId) { }

	private static string MainFileName(string userId) { }

	private static Dictionary<String, DTDRemoteConfigValue> ParseDict(string json) { }

	public static void RenameUser(string oldUserId, string newUserId) { }

	public static void Reset() { }

	public static void Save(RemoteConfigRecord record) { }

	private static string TestFileName(string userId) { }

	private static void TryDelete(string path) { }

	private static void TryPromote(string source, string target) { }

	private static void TryRename(string oldPath, string newPath) { }

}

