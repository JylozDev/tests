namespace Epic.OnlineServices.RTCAdmin;

public struct QueryJoinRoomTokenCompleteCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	private Result <ResultCode>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private object <ClientData>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Utf8String <RoomName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Utf8String <ClientBaseUrl>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private uint <QueryId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private uint <TokenCount>k__BackingField; //Field offset: 0x24

	public Utf8String ClientBaseUrl
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public object ClientData
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public uint QueryId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Result ResultCode
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
		[CompilerGenerated]
		 set { } //Length: 3
	}

	public Utf8String RoomName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public uint TokenCount
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_ClientBaseUrl() { }

	[CompilerGenerated]
	[IsReadOnly]
	public object get_ClientData() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_QueryId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Result get_ResultCode() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_RoomName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_TokenCount() { }

	public override object GetClientData() { }

	public override Nullable<Result> GetResultCode() { }

	[CompilerGenerated]
	public void set_ClientBaseUrl(Utf8String value) { }

	[CompilerGenerated]
	public void set_ClientData(object value) { }

	[CompilerGenerated]
	public void set_QueryId(uint value) { }

	[CompilerGenerated]
	public void set_ResultCode(Result value) { }

	[CompilerGenerated]
	public void set_RoomName(Utf8String value) { }

	[CompilerGenerated]
	public void set_TokenCount(uint value) { }

}

