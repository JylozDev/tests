namespace Epic.OnlineServices.Auth;

public struct LinkAccountCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	private Result <ResultCode>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private object <ClientData>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private EpicAccountId <LocalUserId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<PinGrantInfo> <PinGrantInfo>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private EpicAccountId <SelectedAccountId_DEPRECATED>k__BackingField; //Field offset: 0x40

	public object ClientData
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public EpicAccountId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Nullable<PinGrantInfo> PinGrantInfo
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 29
		[CompilerGenerated]
		 set { } //Length: 36
	}

	public Result ResultCode
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
		[CompilerGenerated]
		 set { } //Length: 3
	}

	public EpicAccountId SelectedAccountId_DEPRECATED
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public object get_ClientData() { }

	[CompilerGenerated]
	[IsReadOnly]
	public EpicAccountId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<PinGrantInfo> get_PinGrantInfo() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Result get_ResultCode() { }

	[CompilerGenerated]
	[IsReadOnly]
	public EpicAccountId get_SelectedAccountId_DEPRECATED() { }

	public override object GetClientData() { }

	public override Nullable<Result> GetResultCode() { }

	[CompilerGenerated]
	public void set_ClientData(object value) { }

	[CompilerGenerated]
	public void set_LocalUserId(EpicAccountId value) { }

	[CompilerGenerated]
	public void set_PinGrantInfo(Nullable<PinGrantInfo> value) { }

	[CompilerGenerated]
	public void set_ResultCode(Result value) { }

	[CompilerGenerated]
	public void set_SelectedAccountId_DEPRECATED(EpicAccountId value) { }

}

