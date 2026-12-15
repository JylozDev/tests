namespace Epic.OnlineServices.RTCData;

public struct DataReceivedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	private object <ClientData>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Utf8String <RoomName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ArraySegment<Byte> <Data>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ProductUserId <ParticipantId>k__BackingField; //Field offset: 0x28

	public object ClientData
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ArraySegment<Byte> Data
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 18
	}

	public ProductUserId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ProductUserId ParticipantId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String RoomName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public object get_ClientData() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ArraySegment<Byte> get_Data() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_ParticipantId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_RoomName() { }

	public override object GetClientData() { }

	public override Nullable<Result> GetResultCode() { }

	[CompilerGenerated]
	public void set_ClientData(object value) { }

	[CompilerGenerated]
	public void set_Data(ArraySegment<Byte> value) { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_ParticipantId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_RoomName(Utf8String value) { }

}

