namespace Epic.OnlineServices.RTCAudio;

public struct SendAudioOptions
{
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <RoomName>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Nullable<AudioBuffer> <Buffer>k__BackingField; //Field offset: 0x10

	public Nullable<AudioBuffer> Buffer
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 21
		[CompilerGenerated]
		 set { } //Length: 28
	}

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

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<AudioBuffer> get_Buffer() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_RoomName() { }

	[CompilerGenerated]
	public void set_Buffer(Nullable<AudioBuffer> value) { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_RoomName(Utf8String value) { }

}

