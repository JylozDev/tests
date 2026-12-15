namespace Epic.OnlineServices.Platform;

public struct WindowsRTCOptions
{
	[CompilerGenerated]
	private Nullable<WindowsRTCOptionsPlatformSpecificOptions> <PlatformSpecificOptions>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private RTCBackgroundMode <BackgroundMode>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private IntPtr <Reserved>k__BackingField; //Field offset: 0x18

	public RTCBackgroundMode BackgroundMode
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Nullable<WindowsRTCOptionsPlatformSpecificOptions> PlatformSpecificOptions
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 10
		[CompilerGenerated]
		 set { } //Length: 17
	}

	public IntPtr Reserved
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	[CompilerGenerated]
	[IsReadOnly]
	public RTCBackgroundMode get_BackgroundMode() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<WindowsRTCOptionsPlatformSpecificOptions> get_PlatformSpecificOptions() { }

	[CompilerGenerated]
	[IsReadOnly]
	public IntPtr get_Reserved() { }

	[CompilerGenerated]
	public void set_BackgroundMode(RTCBackgroundMode value) { }

	[CompilerGenerated]
	public void set_PlatformSpecificOptions(Nullable<WindowsRTCOptionsPlatformSpecificOptions> value) { }

	[CompilerGenerated]
	public void set_Reserved(IntPtr value) { }

}

