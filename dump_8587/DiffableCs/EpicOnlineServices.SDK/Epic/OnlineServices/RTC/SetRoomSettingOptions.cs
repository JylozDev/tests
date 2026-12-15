namespace Epic.OnlineServices.RTC;

public struct SetRoomSettingOptions
{
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <RoomName>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Utf8String <SettingName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Utf8String <SettingValue>k__BackingField; //Field offset: 0x18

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

	public Utf8String SettingName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String SettingValue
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
	public Utf8String get_SettingName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_SettingValue() { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_RoomName(Utf8String value) { }

	[CompilerGenerated]
	public void set_SettingName(Utf8String value) { }

	[CompilerGenerated]
	public void set_SettingValue(Utf8String value) { }

}

