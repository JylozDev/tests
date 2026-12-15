namespace Epic.OnlineServices.AntiCheatCommon;

public struct LogPlayerReviveOptions
{
	[CompilerGenerated]
	private IntPtr <RevivedPlayerHandle>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private IntPtr <ReviverPlayerHandle>k__BackingField; //Field offset: 0x8

	public IntPtr RevivedPlayerHandle
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public IntPtr ReviverPlayerHandle
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	[CompilerGenerated]
	[IsReadOnly]
	public IntPtr get_RevivedPlayerHandle() { }

	[CompilerGenerated]
	[IsReadOnly]
	public IntPtr get_ReviverPlayerHandle() { }

	[CompilerGenerated]
	public void set_RevivedPlayerHandle(IntPtr value) { }

	[CompilerGenerated]
	public void set_ReviverPlayerHandle(IntPtr value) { }

}

