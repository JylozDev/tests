namespace Epic.OnlineServices.AntiCheatClient;

public struct ReceiveMessageFromPeerOptions
{
	[CompilerGenerated]
	private IntPtr <PeerHandle>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ArraySegment<Byte> <Data>k__BackingField; //Field offset: 0x8

	public ArraySegment<Byte> Data
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 18
	}

	public IntPtr PeerHandle
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public ArraySegment<Byte> get_Data() { }

	[CompilerGenerated]
	[IsReadOnly]
	public IntPtr get_PeerHandle() { }

	[CompilerGenerated]
	public void set_Data(ArraySegment<Byte> value) { }

	[CompilerGenerated]
	public void set_PeerHandle(IntPtr value) { }

}

