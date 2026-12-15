namespace GameStates;

public class ConnectionState
{
	[CompilerGenerated]
	private bool <NeedReconnect>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsReplaced>k__BackingField; //Field offset: 0x11
	[CompilerGenerated]
	private int <GameRequestAttempts>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly AuthorizationInfo <AuthorizationInfo>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly RoomConnectionInfo <UserConnectionInfo>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly RoomConnectionInfo <RegionUserConnectionInfo>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly RoomConnectionInfo <BattleConnectionInfo>k__BackingField; //Field offset: 0x30

	public AuthorizationInfo AuthorizationInfo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RoomConnectionInfo BattleConnectionInfo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int GameRequestAttempts
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsReplaced
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool NeedReconnect
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public RoomConnectionInfo RegionUserConnectionInfo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RoomConnectionInfo UserConnectionInfo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ConnectionState() { }

	[CompilerGenerated]
	public AuthorizationInfo get_AuthorizationInfo() { }

	[CompilerGenerated]
	public RoomConnectionInfo get_BattleConnectionInfo() { }

	[CompilerGenerated]
	public int get_GameRequestAttempts() { }

	[CompilerGenerated]
	public bool get_IsReplaced() { }

	[CompilerGenerated]
	public bool get_NeedReconnect() { }

	[CompilerGenerated]
	public RoomConnectionInfo get_RegionUserConnectionInfo() { }

	[CompilerGenerated]
	public RoomConnectionInfo get_UserConnectionInfo() { }

	[CompilerGenerated]
	public void set_GameRequestAttempts(int value) { }

	[CompilerGenerated]
	public void set_IsReplaced(bool value) { }

	[CompilerGenerated]
	public void set_NeedReconnect(bool value) { }

}

