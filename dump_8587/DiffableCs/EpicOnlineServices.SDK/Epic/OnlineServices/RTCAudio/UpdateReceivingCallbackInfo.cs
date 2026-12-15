namespace Epic.OnlineServices.RTCAudio;

public struct UpdateReceivingCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	private Result <ResultCode>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private object <ClientData>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Utf8String <RoomName>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ProductUserId <ParticipantId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <AudioEnabled>k__BackingField; //Field offset: 0x28

	public bool AudioEnabled
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public object ClientData
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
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

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_AudioEnabled() { }

	[CompilerGenerated]
	[IsReadOnly]
	public object get_ClientData() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_ParticipantId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Result get_ResultCode() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_RoomName() { }

	public override object GetClientData() { }

	public override Nullable<Result> GetResultCode() { }

	[CompilerGenerated]
	public void set_AudioEnabled(bool value) { }

	[CompilerGenerated]
	public void set_ClientData(object value) { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_ParticipantId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_ResultCode(Result value) { }

	[CompilerGenerated]
	public void set_RoomName(Utf8String value) { }

}

