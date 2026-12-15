namespace DevToDev.Analytics.UnityWrapper.Windows;

public sealed class DTDRemoteConfigUpdate
{
	[CompilerGenerated]
	private readonly DTDRemoteConfigChangeKey[] <Keys>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <UserCounting>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <ActiveUserId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IDictionary<String, Int32> <UsersData>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly string <RemoteConfigData>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly string <TestExperimentData>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly DTDRemoteConfigCollection <RemoteConfig>k__BackingField; //Field offset: 0x40

	public string ActiveUserId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DTDRemoteConfigChangeKey[] Keys
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DTDRemoteConfigCollection RemoteConfig
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string RemoteConfigData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string TestExperimentData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool UserCounting
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IDictionary<String, Int32> UsersData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal DTDRemoteConfigUpdate(DTDRemoteConfigChangeKey[] keys, bool userCounting, string activeUserId, IDictionary<String, Int32> usersData, string remoteConfigData, string testExperimentData, DTDRemoteConfigCollection remoteConfig) { }

	[CompilerGenerated]
	public string get_ActiveUserId() { }

	[CompilerGenerated]
	public DTDRemoteConfigChangeKey[] get_Keys() { }

	[CompilerGenerated]
	public DTDRemoteConfigCollection get_RemoteConfig() { }

	[CompilerGenerated]
	public string get_RemoteConfigData() { }

	[CompilerGenerated]
	public string get_TestExperimentData() { }

	[CompilerGenerated]
	public bool get_UserCounting() { }

	[CompilerGenerated]
	public IDictionary<String, Int32> get_UsersData() { }

}

