namespace Epic.OnlineServices.RTCAudio;

public struct AudioBuffer
{
	[CompilerGenerated]
	private Int16[] <Frames>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private uint <SampleRate>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private uint <Channels>k__BackingField; //Field offset: 0xC

	public uint Channels
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Int16[] Frames
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public uint SampleRate
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_Channels() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Int16[] get_Frames() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_SampleRate() { }

	[CompilerGenerated]
	public void set_Channels(uint value) { }

	[CompilerGenerated]
	public void set_Frames(Int16[] value) { }

	[CompilerGenerated]
	public void set_SampleRate(uint value) { }

}

