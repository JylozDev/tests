namespace Epic.OnlineServices.Platform;

public struct RTCOptions
{
	[CompilerGenerated]
	private IntPtr <PlatformSpecificOptions>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private RTCBackgroundMode <BackgroundMode>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private IntPtr <Reserved>k__BackingField; //Field offset: 0x10

	public RTCBackgroundMode BackgroundMode
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public IntPtr PlatformSpecificOptions
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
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
	public IntPtr get_PlatformSpecificOptions() { }

	[CompilerGenerated]
	[IsReadOnly]
	public IntPtr get_Reserved() { }

	[CompilerGenerated]
	public void set_BackgroundMode(RTCBackgroundMode value) { }

	[CompilerGenerated]
	public void set_PlatformSpecificOptions(IntPtr value) { }

	[CompilerGenerated]
	public void set_Reserved(IntPtr value) { }

}

