namespace Epic.OnlineServices.RTCAdmin;

public struct QueryJoinRoomTokenOptions
{
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <RoomName>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private ProductUserId[] <TargetUserIds>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Utf8String[] <TargetUserIpAddresses>k__BackingField; //Field offset: 0x18

	public ProductUserId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Utf8String RoomName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ProductUserId[] TargetUserIds
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String[] TargetUserIpAddresses
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_RoomName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId[] get_TargetUserIds() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String[] get_TargetUserIpAddresses() { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_RoomName(Utf8String value) { }

	[CompilerGenerated]
	public void set_TargetUserIds(ProductUserId[] value) { }

	[CompilerGenerated]
	public void set_TargetUserIpAddresses(Utf8String[] value) { }

}

