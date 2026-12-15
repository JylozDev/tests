namespace Epic.OnlineServices.Sessions;

public struct RegisterPlayersCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	private Result <ResultCode>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private object <ClientData>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private ProductUserId[] <RegisteredPlayers>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ProductUserId[] <SanctionedPlayers>k__BackingField; //Field offset: 0x18

	public object ClientData
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ProductUserId[] RegisteredPlayers
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Result ResultCode
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
		[CompilerGenerated]
		 set { } //Length: 3
	}

	public ProductUserId[] SanctionedPlayers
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
	public ProductUserId[] get_RegisteredPlayers() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Result get_ResultCode() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId[] get_SanctionedPlayers() { }

	public override object GetClientData() { }

	public override Nullable<Result> GetResultCode() { }

	[CompilerGenerated]
	public void set_ClientData(object value) { }

	[CompilerGenerated]
	public void set_RegisteredPlayers(ProductUserId[] value) { }

	[CompilerGenerated]
	public void set_ResultCode(Result value) { }

	[CompilerGenerated]
	public void set_SanctionedPlayers(ProductUserId[] value) { }

}

