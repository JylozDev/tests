namespace GameStates;

public class RoomConnectionInfo
{
	[CompilerGenerated]
	private AddressFamily <AddressFamily>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsNetworkHostStarted>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private bool <NeedWaitStopped>k__BackingField; //Field offset: 0x15
	[CompilerGenerated]
	private int <DefaultRtt>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <Id>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <HasActualConnectData>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <Host>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private int <Port>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <Token>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <Destination>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private string <AuthorizedDestination>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private string <Peer>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private bool <IsConnected>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private bool <IsAuthorized>k__BackingField; //Field offset: 0x61
	[CompilerGenerated]
	private bool <IsProcessing>k__BackingField; //Field offset: 0x62
	[CompilerGenerated]
	private int <LastDisconnectReason>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	private readonly List<Byte[]> <DroppedRequestsBySecurityViolationDisconnect>k__BackingField; //Field offset: 0x68

	public AddressFamily AddressFamily
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string AuthorizedDestination
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int DefaultRtt
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string Destination
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public List<Byte[]> DroppedRequestsBySecurityViolationDisconnect
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public private bool HasActualConnectData
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string Host
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string Id
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsAuthorized
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsConnected
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsHostExist
	{
		 get { } //Length: 42
	}

	public bool IsNetworkHostStarted
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsProcessing
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int LastDisconnectReason
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool NeedWaitStopped
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string Peer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int Port
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string Token
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RoomConnectionInfo(string id) { }

	[CompilerGenerated]
	public AddressFamily get_AddressFamily() { }

	[CompilerGenerated]
	public string get_AuthorizedDestination() { }

	[CompilerGenerated]
	public int get_DefaultRtt() { }

	[CompilerGenerated]
	public string get_Destination() { }

	[CompilerGenerated]
	public List<Byte[]> get_DroppedRequestsBySecurityViolationDisconnect() { }

	[CompilerGenerated]
	private bool get_HasActualConnectData() { }

	[CompilerGenerated]
	public string get_Host() { }

	[CompilerGenerated]
	public string get_Id() { }

	[CompilerGenerated]
	public bool get_IsAuthorized() { }

	[CompilerGenerated]
	public bool get_IsConnected() { }

	public bool get_IsHostExist() { }

	[CompilerGenerated]
	public bool get_IsNetworkHostStarted() { }

	[CompilerGenerated]
	public bool get_IsProcessing() { }

	[CompilerGenerated]
	public int get_LastDisconnectReason() { }

	[CompilerGenerated]
	public bool get_NeedWaitStopped() { }

	[CompilerGenerated]
	public string get_Peer() { }

	[CompilerGenerated]
	public int get_Port() { }

	[CompilerGenerated]
	public string get_Token() { }

	[CompilerGenerated]
	public void set_AddressFamily(AddressFamily value) { }

	[CompilerGenerated]
	public void set_AuthorizedDestination(string value) { }

	[CompilerGenerated]
	public void set_DefaultRtt(int value) { }

	[CompilerGenerated]
	public void set_Destination(string value) { }

	[CompilerGenerated]
	public void set_HasActualConnectData(bool value) { }

	[CompilerGenerated]
	public void set_Host(string value) { }

	[CompilerGenerated]
	public void set_IsAuthorized(bool value) { }

	[CompilerGenerated]
	public void set_IsConnected(bool value) { }

	[CompilerGenerated]
	public void set_IsNetworkHostStarted(bool value) { }

	[CompilerGenerated]
	public void set_IsProcessing(bool value) { }

	[CompilerGenerated]
	public void set_LastDisconnectReason(int value) { }

	[CompilerGenerated]
	public void set_NeedWaitStopped(bool value) { }

	[CompilerGenerated]
	public void set_Peer(string value) { }

	[CompilerGenerated]
	public void set_Port(int value) { }

	[CompilerGenerated]
	public void set_Token(string value) { }

}

