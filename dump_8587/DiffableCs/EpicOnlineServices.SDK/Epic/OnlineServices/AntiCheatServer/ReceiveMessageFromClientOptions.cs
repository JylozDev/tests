namespace Epic.OnlineServices.AntiCheatServer;

public struct ReceiveMessageFromClientOptions
{
	[CompilerGenerated]
	private IntPtr <ClientHandle>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ArraySegment<Byte> <Data>k__BackingField; //Field offset: 0x8

	public IntPtr ClientHandle
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ArraySegment<Byte> Data
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 18
	}

	[CompilerGenerated]
	[IsReadOnly]
	public IntPtr get_ClientHandle() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ArraySegment<Byte> get_Data() { }

	[CompilerGenerated]
	public void set_ClientHandle(IntPtr value) { }

	[CompilerGenerated]
	public void set_Data(ArraySegment<Byte> value) { }

}

