namespace Epic.OnlineServices.IntegratedPlatform;

public struct UserLoginStatusChangedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	private object <ClientData>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <PlatformType>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Utf8String <LocalPlatformUserId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private EpicAccountId <AccountId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ProductUserId <ProductUserId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private LoginStatus <PreviousLoginStatus>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private LoginStatus <CurrentLoginStatus>k__BackingField; //Field offset: 0x2C

	public EpicAccountId AccountId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public object ClientData
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public LoginStatus CurrentLoginStatus
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String LocalPlatformUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String PlatformType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public LoginStatus PreviousLoginStatus
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ProductUserId ProductUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public EpicAccountId get_AccountId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public object get_ClientData() { }

	[CompilerGenerated]
	[IsReadOnly]
	public LoginStatus get_CurrentLoginStatus() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_LocalPlatformUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_PlatformType() { }

	[CompilerGenerated]
	[IsReadOnly]
	public LoginStatus get_PreviousLoginStatus() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_ProductUserId() { }

	public override object GetClientData() { }

	public override Nullable<Result> GetResultCode() { }

	[CompilerGenerated]
	public void set_AccountId(EpicAccountId value) { }

	[CompilerGenerated]
	public void set_ClientData(object value) { }

	[CompilerGenerated]
	public void set_CurrentLoginStatus(LoginStatus value) { }

	[CompilerGenerated]
	public void set_LocalPlatformUserId(Utf8String value) { }

	[CompilerGenerated]
	public void set_PlatformType(Utf8String value) { }

	[CompilerGenerated]
	public void set_PreviousLoginStatus(LoginStatus value) { }

	[CompilerGenerated]
	public void set_ProductUserId(ProductUserId value) { }

}

