namespace Epic.OnlineServices.RTCAudio;

public struct SetAudioInputSettingsOptions
{
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <DeviceId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private float <Volume>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <PlatformAEC>k__BackingField; //Field offset: 0x14

	public Utf8String DeviceId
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
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool PlatformAEC
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public float Volume
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_DeviceId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_PlatformAEC() { }

	[CompilerGenerated]
	[IsReadOnly]
	public float get_Volume() { }

	[CompilerGenerated]
	public void set_DeviceId(Utf8String value) { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_PlatformAEC(bool value) { }

	[CompilerGenerated]
	public void set_Volume(float value) { }

}

