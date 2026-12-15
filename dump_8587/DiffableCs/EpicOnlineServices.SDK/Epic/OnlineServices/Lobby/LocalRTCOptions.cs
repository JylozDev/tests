namespace Epic.OnlineServices.Lobby;

public struct LocalRTCOptions
{
	[CompilerGenerated]
	private uint <Flags>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private bool <UseManualAudioInput>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	private bool <UseManualAudioOutput>k__BackingField; //Field offset: 0x5
	[CompilerGenerated]
	private bool <LocalAudioDeviceInputStartsMuted>k__BackingField; //Field offset: 0x6
	[CompilerGenerated]
	private IntPtr <Reserved>k__BackingField; //Field offset: 0x8

	public uint Flags
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
		[CompilerGenerated]
		 set { } //Length: 3
	}

	public bool LocalAudioDeviceInputStartsMuted
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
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

	public bool UseManualAudioInput
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool UseManualAudioOutput
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_Flags() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_LocalAudioDeviceInputStartsMuted() { }

	[CompilerGenerated]
	[IsReadOnly]
	public IntPtr get_Reserved() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_UseManualAudioInput() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_UseManualAudioOutput() { }

	[CompilerGenerated]
	public void set_Flags(uint value) { }

	[CompilerGenerated]
	public void set_LocalAudioDeviceInputStartsMuted(bool value) { }

	[CompilerGenerated]
	public void set_Reserved(IntPtr value) { }

	[CompilerGenerated]
	public void set_UseManualAudioInput(bool value) { }

	[CompilerGenerated]
	public void set_UseManualAudioOutput(bool value) { }

}

