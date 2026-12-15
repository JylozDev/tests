namespace Epic.OnlineServices.RTCAudio;

public struct SetInputDeviceSettingsOptions
{
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <RealDeviceId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private bool <PlatformAEC>k__BackingField; //Field offset: 0x10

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

	public Utf8String RealDeviceId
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
	public bool get_PlatformAEC() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_RealDeviceId() { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_PlatformAEC(bool value) { }

	[CompilerGenerated]
	public void set_RealDeviceId(Utf8String value) { }

}

