namespace Epic.OnlineServices.AntiCheatCommon;

public struct SetClientDetailsOptions
{
	[CompilerGenerated]
	private IntPtr <ClientHandle>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private AntiCheatCommonClientFlags <ClientFlags>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private AntiCheatCommonClientInput <ClientInputMethod>k__BackingField; //Field offset: 0xC

	public AntiCheatCommonClientFlags ClientFlags
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public IntPtr ClientHandle
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public AntiCheatCommonClientInput ClientInputMethod
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public AntiCheatCommonClientFlags get_ClientFlags() { }

	[CompilerGenerated]
	[IsReadOnly]
	public IntPtr get_ClientHandle() { }

	[CompilerGenerated]
	[IsReadOnly]
	public AntiCheatCommonClientInput get_ClientInputMethod() { }

	[CompilerGenerated]
	public void set_ClientFlags(AntiCheatCommonClientFlags value) { }

	[CompilerGenerated]
	public void set_ClientHandle(IntPtr value) { }

	[CompilerGenerated]
	public void set_ClientInputMethod(AntiCheatCommonClientInput value) { }

}

