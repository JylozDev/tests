namespace Epic.OnlineServices.AntiCheatCommon;

public struct OnMessageToClientCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	private object <ClientData>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private IntPtr <ClientHandle>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private ArraySegment<Byte> <MessageData>k__BackingField; //Field offset: 0x10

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

	public ArraySegment<Byte> MessageData
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 18
	}

	[CompilerGenerated]
	[IsReadOnly]
	public object get_ClientData() { }

	[CompilerGenerated]
	[IsReadOnly]
	public IntPtr get_ClientHandle() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ArraySegment<Byte> get_MessageData() { }

	public override object GetClientData() { }

	public override Nullable<Result> GetResultCode() { }

	[CompilerGenerated]
	public void set_ClientData(object value) { }

	[CompilerGenerated]
	public void set_ClientHandle(IntPtr value) { }

	[CompilerGenerated]
	public void set_MessageData(ArraySegment<Byte> value) { }

}

