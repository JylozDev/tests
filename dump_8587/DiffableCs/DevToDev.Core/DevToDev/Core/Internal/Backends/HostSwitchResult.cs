namespace DevToDev.Core.Internal.Backends;

[IsReadOnly]
internal struct HostSwitchResult
{
	[CompilerGenerated]
	private readonly HostSwitchResultKind <Kind>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <FailedHost>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly string <CurrentHost>k__BackingField; //Field offset: 0x10

	public string CurrentHost
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string FailedHost
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HostSwitchResultKind Kind
	{
		[CompilerGenerated]
		 get { } //Length: 3
	}

	private HostSwitchResult(HostSwitchResultKind kind, string failedHost, string currentHost) { }

	public static HostSwitchResult AlreadySwitched(string currentHost) { }

	public static HostSwitchResult Exhausted() { }

	[CompilerGenerated]
	public string get_CurrentHost() { }

	[CompilerGenerated]
	public string get_FailedHost() { }

	[CompilerGenerated]
	public HostSwitchResultKind get_Kind() { }

	public static HostSwitchResult Switched(string failedHost, string nextHost) { }

}

