namespace Epic.OnlineServices.AntiCheatServer;

public struct SetClientNetworkStateOptions
{
	[CompilerGenerated]
	private IntPtr <ClientHandle>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private bool <IsNetworkActive>k__BackingField; //Field offset: 0x8

	public IntPtr ClientHandle
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsNetworkActive
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public IntPtr get_ClientHandle() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_IsNetworkActive() { }

	[CompilerGenerated]
	public void set_ClientHandle(IntPtr value) { }

	[CompilerGenerated]
	public void set_IsNetworkActive(bool value) { }

}

