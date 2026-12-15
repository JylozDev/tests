namespace Epic.OnlineServices.CustomInvites;

public struct SendCustomNativeInviteRequestedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	private object <ClientData>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ulong <UiEventId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Utf8String <TargetNativeAccountType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Utf8String <TargetUserNativeAccountId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Utf8String <InviteId>k__BackingField; //Field offset: 0x28

	public object ClientData
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Utf8String InviteId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ProductUserId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String TargetNativeAccountType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String TargetUserNativeAccountId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ulong UiEventId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	[CompilerGenerated]
	[IsReadOnly]
	public object get_ClientData() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_InviteId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_TargetNativeAccountType() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_TargetUserNativeAccountId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_UiEventId() { }

	public override object GetClientData() { }

	public override Nullable<Result> GetResultCode() { }

	[CompilerGenerated]
	public void set_ClientData(object value) { }

	[CompilerGenerated]
	public void set_InviteId(Utf8String value) { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_TargetNativeAccountType(Utf8String value) { }

	[CompilerGenerated]
	public void set_TargetUserNativeAccountId(Utf8String value) { }

	[CompilerGenerated]
	public void set_UiEventId(ulong value) { }

}

