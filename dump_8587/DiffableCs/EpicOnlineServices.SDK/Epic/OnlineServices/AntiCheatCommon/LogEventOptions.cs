namespace Epic.OnlineServices.AntiCheatCommon;

public struct LogEventOptions
{
	[CompilerGenerated]
	private IntPtr <ClientHandle>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private uint <EventId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private LogEventParamPair[] <Params>k__BackingField; //Field offset: 0x10

	public IntPtr ClientHandle
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public uint EventId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public LogEventParamPair[] Params
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public IntPtr get_ClientHandle() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_EventId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public LogEventParamPair[] get_Params() { }

	[CompilerGenerated]
	public void set_ClientHandle(IntPtr value) { }

	[CompilerGenerated]
	public void set_EventId(uint value) { }

	[CompilerGenerated]
	public void set_Params(LogEventParamPair[] value) { }

}

