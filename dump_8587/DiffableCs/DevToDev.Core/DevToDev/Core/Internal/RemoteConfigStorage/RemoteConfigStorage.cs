namespace DevToDev.Core.Internal.RemoteConfigStorage;

internal class RemoteConfigStorage : IRemoteConfigStorage, IReleasable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public string userId; //Field offset: 0x10
		public RemoteConfigStorage <>4__this; //Field offset: 0x18
		public bool isDefault; //Field offset: 0x20

		public <>c__DisplayClass21_0() { }

		internal void <RenameActiveConfig>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		public RemoteConfigStorage <>4__this; //Field offset: 0x10
		public string fromUserId; //Field offset: 0x18
		public string toUserId; //Field offset: 0x20

		public <>c__DisplayClass22_0() { }

		internal void <RenameConfig>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		public RemoteConfigStorage <>4__this; //Field offset: 0x10
		public string userId; //Field offset: 0x18
		public bool cacheTestExperiment; //Field offset: 0x20

		public <>c__DisplayClass23_0() { }

		internal void <ReadConfig>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		public RemoteConfigStorage <>4__this; //Field offset: 0x10
		public string userId; //Field offset: 0x18
		public bool isDefault; //Field offset: 0x20
		public IDictionary<String, RemoteConfigValue> config; //Field offset: 0x28
		public IDictionary<String, RemoteConfigValue> testConfig; //Field offset: 0x30

		public <>c__DisplayClass28_0() { }

		internal void <WriteConfig>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		public RemoteConfigStorage <>4__this; //Field offset: 0x10
		public String[] usersIds; //Field offset: 0x18

		public <>c__DisplayClass29_0() { }

		internal void <RemoveInactiveConfigs>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		public RemoteConfigStorage <>4__this; //Field offset: 0x10
		public bool isUserCounting; //Field offset: 0x18

		public <>c__DisplayClass34_0() { }

		internal void <SetCountingType>b__0() { }

	}

	[CompilerGenerated]
	private bool <CurrentConfigIsUsed>k__BackingField; //Field offset: 0x10
	private readonly RemoteConfigConst remoteConfigConst; //Field offset: 0x14
	private readonly IStorageSettings storageSettings; //Field offset: 0x20
	private readonly ITaskQueue remoteConfigStorageQueue; //Field offset: 0x28
	private IDictionary<String, RemoteConfigValue> localAciveConfig; //Field offset: 0x30
	private IDictionary<String, RemoteConfigValue> localNewConfig; //Field offset: 0x38
	private string appId; //Field offset: 0x40
	private bool isRead; //Field offset: 0x48
	private string documentsDir; //Field offset: 0x50
	private Action onComplete; //Field offset: 0x58
	private string activeUserFolder; //Field offset: 0x60

	public override bool CurrentConfigIsUsed
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public RemoteConfigStorage(IStorageSettings storageSettings, ITaskQueue remoteConfigStorageQueue) { }

	[CompilerGenerated]
	private void <ActivateNewConfig>b__26_0() { }

	[CompilerGenerated]
	private void <DeleteActiveConfigFiles>b__31_0() { }

	[CompilerGenerated]
	private void <DeleteTestExperimentFiles>b__32_0() { }

	[CompilerGenerated]
	private void <SetOnCompleteCallback>b__18_0() { }

	public override void ActivateNewConfig() { }

	public override void ClearLocalConfigs() { }

	public override void DeleteActiveConfig() { }

	public override void DeleteActiveConfigFiles() { }

	public override void DeleteTestExperimentFiles() { }

	private void DeleteTestExperimentFilesFor(string folder) { }

	[CompilerGenerated]
	public override bool get_CurrentConfigIsUsed() { }

	public override IDictionary<String, RemoteConfigValue> GetActiveConfig() { }

	private string GetActiveOnDeviceCounting(string docDir, DirectoryInfo[] allFolders, string currentUserId) { }

	private string GetActiveOnUserCounting(string docDir, DirectoryInfo[] allFolders, string currentUserId) { }

	private DirectoryInfo[] GetAllFolders() { }

	private DirectoryInfo[] GetFolders() { }

	private string GetStorageFolder() { }

	public override void Initialize(string appId) { }

	public override bool IsAlreadyRead() { }

	public override void ReadConfig(string userId, bool cacheTestExperiment = false) { }

	private static IDictionary<String, RemoteConfigValue> ReadLocalConfig(string path) { }

	public override void Release() { }

	public override void RemoveInactiveConfigs(String[] usersIds) { }

	public override void RenameActiveConfig(string userId, bool isDefault) { }

	public override void RenameConfig(string fromUserId, string toUserId) { }

	public override void ResetIsReady() { }

	[CompilerGenerated]
	public override void set_CurrentConfigIsUsed(bool value) { }

	public override void SetCountingType(bool isUserCounting) { }

	public override void SetOnCompleteCallback(Action callback) { }

	private static void TryDeleteDirectory(string path) { }

	private static void TryDeleteFile(string path) { }

	private static void TryMove(string source, string destination) { }

	public override void UpdateNewConfig(IDictionary<String, RemoteConfigValue> newConfig) { }

	public override void WriteConfig(string userId, bool isDefault, IDictionary<String, RemoteConfigValue> config, IDictionary<String, RemoteConfigValue> testConfig) { }

	public override void WriteConfig(string userId, bool isDefault, IDictionary<String, RemoteConfigValue> config) { }

}

