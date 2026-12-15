namespace DevToDev.Core.Internal.Backends.Json.ABTests;

internal class RemoteConfigJson
{
	[CompilerGenerated]
	private UserDataJson <userData>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ABTestsExperimentJson[] <Experiments>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private long <ExperimentsVersion>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private long <RemoteVersion>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private ABTestsUserProperties <UserProperties>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private IDictionary<String, Object> <RemoteParameters>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private IDictionary<String, Object> <RemoteDefaults>k__BackingField; //Field offset: 0x40

	[JsonProperty("experiments")]
	public ABTestsExperimentJson[] Experiments
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonProperty("experimentsVersion")]
	public long ExperimentsVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	[JsonProperty("remoteDefault")]
	public IDictionary<String, Object> RemoteDefaults
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonProperty("remote")]
	public IDictionary<String, Object> RemoteParameters
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonProperty("remoteVersion")]
	public long RemoteVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	[JsonProperty("userData")]
	public UserDataJson userData
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonProperty("userProperties")]
	public ABTestsUserProperties UserProperties
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RemoteConfigJson() { }

	[CompilerGenerated]
	public ABTestsExperimentJson[] get_Experiments() { }

	[CompilerGenerated]
	public long get_ExperimentsVersion() { }

	[CompilerGenerated]
	public IDictionary<String, Object> get_RemoteDefaults() { }

	[CompilerGenerated]
	public IDictionary<String, Object> get_RemoteParameters() { }

	[CompilerGenerated]
	public long get_RemoteVersion() { }

	[CompilerGenerated]
	public UserDataJson get_userData() { }

	[CompilerGenerated]
	public ABTestsUserProperties get_UserProperties() { }

	[CompilerGenerated]
	public void set_Experiments(ABTestsExperimentJson[] value) { }

	[CompilerGenerated]
	public void set_ExperimentsVersion(long value) { }

	[CompilerGenerated]
	public void set_RemoteDefaults(IDictionary<String, Object> value) { }

	[CompilerGenerated]
	public void set_RemoteParameters(IDictionary<String, Object> value) { }

	[CompilerGenerated]
	public void set_RemoteVersion(long value) { }

	[CompilerGenerated]
	public void set_userData(UserDataJson value) { }

	[CompilerGenerated]
	public void set_UserProperties(ABTestsUserProperties value) { }

}

