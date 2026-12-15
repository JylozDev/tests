namespace Epic.OnlineServices.RTC;

public struct ParticipantStatusChangedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	private object <ClientData>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Utf8String <RoomName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ProductUserId <ParticipantId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private RTCParticipantStatus <ParticipantStatus>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private ParticipantMetadata[] <ParticipantMetadata>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <ParticipantInBlocklist>k__BackingField; //Field offset: 0x30

	public object ClientData
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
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

	public bool ParticipantInBlocklist
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ParticipantMetadata[] ParticipantMetadata
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RTCParticipantStatus ParticipantStatus
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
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
	public ProductUserId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_ParticipantId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_ParticipantInBlocklist() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ParticipantMetadata[] get_ParticipantMetadata() { }

	[CompilerGenerated]
	[IsReadOnly]
	public RTCParticipantStatus get_ParticipantStatus() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_RoomName() { }

	public override object GetClientData() { }

	public override Nullable<Result> GetResultCode() { }

	[CompilerGenerated]
	public void set_ClientData(object value) { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_ParticipantId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_ParticipantInBlocklist(bool value) { }

	[CompilerGenerated]
	public void set_ParticipantMetadata(ParticipantMetadata[] value) { }

	[CompilerGenerated]
	public void set_ParticipantStatus(RTCParticipantStatus value) { }

	[CompilerGenerated]
	public void set_RoomName(Utf8String value) { }

}

