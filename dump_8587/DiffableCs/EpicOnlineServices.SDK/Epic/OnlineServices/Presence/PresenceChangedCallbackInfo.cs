namespace Epic.OnlineServices.Presence;

public struct PresenceChangedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	private object <ClientData>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private EpicAccountId <LocalUserId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private EpicAccountId <PresenceUserId>k__BackingField; //Field offset: 0x10

	public object ClientData
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public EpicAccountId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public EpicAccountId PresenceUserId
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
	public EpicAccountId get_PresenceUserId() { }

	public override object GetClientData() { }

	public override Nullable<Result> GetResultCode() { }

	[CompilerGenerated]
	public void set_ClientData(object value) { }

	[CompilerGenerated]
	public void set_LocalUserId(EpicAccountId value) { }

	[CompilerGenerated]
	public void set_PresenceUserId(EpicAccountId value) { }

}

