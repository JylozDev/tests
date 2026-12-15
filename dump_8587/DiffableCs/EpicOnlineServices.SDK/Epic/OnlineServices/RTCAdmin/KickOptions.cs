namespace Epic.OnlineServices.RTCAdmin;

public struct KickOptions
{
	[CompilerGenerated]
	private Utf8String <RoomName>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ProductUserId <TargetUserId>k__BackingField; //Field offset: 0x8

	public Utf8String RoomName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ProductUserId TargetUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_RoomName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_TargetUserId() { }

	[CompilerGenerated]
	public void set_RoomName(Utf8String value) { }

	[CompilerGenerated]
	public void set_TargetUserId(ProductUserId value) { }

}

