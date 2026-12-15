namespace Epic.OnlineServices.AntiCheatCommon;

public struct OnClientAuthStatusChangedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	private object <ClientData>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private IntPtr <ClientHandle>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private AntiCheatCommonClientAuthStatus <ClientAuthStatus>k__BackingField; //Field offset: 0x10

	public AntiCheatCommonClientAuthStatus ClientAuthStatus
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public object ClientData
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public IntPtr ClientHandle
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	[CompilerGenerated]
	[IsReadOnly]
	public AntiCheatCommonClientAuthStatus get_ClientAuthStatus() { }

	[CompilerGenerated]
	[IsReadOnly]
	public object get_ClientData() { }

	[CompilerGenerated]
	[IsReadOnly]
	public IntPtr get_ClientHandle() { }

	public override object GetClientData() { }

	public override Nullable<Result> GetResultCode() { }

	[CompilerGenerated]
	public void set_ClientAuthStatus(AntiCheatCommonClientAuthStatus value) { }

	[CompilerGenerated]
	public void set_ClientData(object value) { }

	[CompilerGenerated]
	public void set_ClientHandle(IntPtr value) { }

}

