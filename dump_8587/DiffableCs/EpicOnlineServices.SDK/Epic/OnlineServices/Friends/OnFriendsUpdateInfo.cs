namespace Epic.OnlineServices.Friends;

public struct OnFriendsUpdateInfo : ICallbackInfo
{
	[CompilerGenerated]
	private object <ClientData>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private EpicAccountId <LocalUserId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private EpicAccountId <TargetUserId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private FriendsStatus <PreviousStatus>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private FriendsStatus <CurrentStatus>k__BackingField; //Field offset: 0x1C

	public object ClientData
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public FriendsStatus CurrentStatus
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public EpicAccountId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public FriendsStatus PreviousStatus
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public EpicAccountId TargetUserId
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
	public FriendsStatus get_CurrentStatus() { }

	[CompilerGenerated]
	[IsReadOnly]
	public EpicAccountId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public FriendsStatus get_PreviousStatus() { }

	[CompilerGenerated]
	[IsReadOnly]
	public EpicAccountId get_TargetUserId() { }

	public override object GetClientData() { }

	public override Nullable<Result> GetResultCode() { }

	[CompilerGenerated]
	public void set_ClientData(object value) { }

	[CompilerGenerated]
	public void set_CurrentStatus(FriendsStatus value) { }

	[CompilerGenerated]
	public void set_LocalUserId(EpicAccountId value) { }

	[CompilerGenerated]
	public void set_PreviousStatus(FriendsStatus value) { }

	[CompilerGenerated]
	public void set_TargetUserId(EpicAccountId value) { }

}

