namespace Epic.OnlineServices.RTCAudio;

public struct OutputDeviceInformation
{
	[CompilerGenerated]
	private bool <DefaultDevice>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <DeviceId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Utf8String <DeviceName>k__BackingField; //Field offset: 0x10

	public bool DefaultDevice
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 3
	}

	public Utf8String DeviceId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String DeviceName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_DefaultDevice() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_DeviceId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_DeviceName() { }

	[CompilerGenerated]
	public void set_DefaultDevice(bool value) { }

	[CompilerGenerated]
	public void set_DeviceId(Utf8String value) { }

	[CompilerGenerated]
	public void set_DeviceName(Utf8String value) { }

}

