namespace Epic.OnlineServices.Mods;

public struct UninstallModCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	private Result <ResultCode>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private EpicAccountId <LocalUserId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private object <ClientData>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<ModIdentifier> <Mod>k__BackingField; //Field offset: 0x18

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

	public Nullable<ModIdentifier> Mod
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 27
		[CompilerGenerated]
		 set { } //Length: 34
	}

	public Result ResultCode
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
		[CompilerGenerated]
		 set { } //Length: 3
	}

	[CompilerGenerated]
	[IsReadOnly]
	public object get_ClientData() { }

	[CompilerGenerated]
	[IsReadOnly]
	public EpicAccountId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<ModIdentifier> get_Mod() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Result get_ResultCode() { }

	public override object GetClientData() { }

	public override Nullable<Result> GetResultCode() { }

	[CompilerGenerated]
	public void set_ClientData(object value) { }

	[CompilerGenerated]
	public void set_LocalUserId(EpicAccountId value) { }

	[CompilerGenerated]
	public void set_Mod(Nullable<ModIdentifier> value) { }

	[CompilerGenerated]
	public void set_ResultCode(Result value) { }

}

