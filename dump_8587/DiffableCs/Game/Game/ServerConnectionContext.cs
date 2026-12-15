namespace Game;

public class ServerConnectionContext : IEquatable<ServerConnectionContext>
{
	[CompilerGenerated]
	private readonly IGhApiClient <GhApiClient>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IUrlSelector <UrlSelector>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ISteamOpsApiClient <SteamOpsApiClient>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IHost <UserHost>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IHost <RegionHost>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IHost <BattleHost>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IDns <Dns>k__BackingField; //Field offset: 0x40

	public IHost BattleHost
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IDns Dns
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public IGhApiClient GhApiClient
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IHost RegionHost
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ISteamOpsApiClient SteamOpsApiClient
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IUrlSelector UrlSelector
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IHost UserHost
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ServerConnectionContext(IGhApiClient GhApiClient, IUrlSelector UrlSelector, ISteamOpsApiClient SteamOpsApiClient, IHost UserHost, IHost RegionHost, IHost BattleHost, IDns Dns) { }

	[CompilerGenerated]
	protected ServerConnectionContext(ServerConnectionContext original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override ServerConnectionContext <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out IGhApiClient GhApiClient, out IUrlSelector UrlSelector, out ISteamOpsApiClient SteamOpsApiClient, out IHost UserHost, out IHost RegionHost, out IHost BattleHost, out IDns Dns) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ServerConnectionContext other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public IHost get_BattleHost() { }

	[CompilerGenerated]
	public IDns get_Dns() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public IGhApiClient get_GhApiClient() { }

	[CompilerGenerated]
	public IHost get_RegionHost() { }

	[CompilerGenerated]
	public ISteamOpsApiClient get_SteamOpsApiClient() { }

	[CompilerGenerated]
	public IUrlSelector get_UrlSelector() { }

	[CompilerGenerated]
	public IHost get_UserHost() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ServerConnectionContext left, ServerConnectionContext right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ServerConnectionContext left, ServerConnectionContext right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_BattleHost(IHost value) { }

	[CompilerGenerated]
	public void set_Dns(IDns value) { }

	[CompilerGenerated]
	public void set_GhApiClient(IGhApiClient value) { }

	[CompilerGenerated]
	public void set_RegionHost(IHost value) { }

	[CompilerGenerated]
	public void set_SteamOpsApiClient(ISteamOpsApiClient value) { }

	[CompilerGenerated]
	public void set_UrlSelector(IUrlSelector value) { }

	[CompilerGenerated]
	public void set_UserHost(IHost value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

