namespace Epic.OnlineServices.Connect;

public struct VerifyIdTokenCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	private Result <ResultCode>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private object <ClientData>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private ProductUserId <ProductUserId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsAccountInfoPresent>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ExternalAccountType <AccountIdType>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private Utf8String <AccountId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Utf8String <Platform>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Utf8String <DeviceType>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Utf8String <ClientId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Utf8String <ProductId>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private Utf8String <SandboxId>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private Utf8String <DeploymentId>k__BackingField; //Field offset: 0x50

	public Utf8String AccountId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ExternalAccountType AccountIdType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public object ClientData
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String ClientId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String DeploymentId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String DeviceType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool IsAccountInfoPresent
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String Platform
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String ProductId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ProductUserId ProductUserId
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

	public Utf8String SandboxId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_AccountId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ExternalAccountType get_AccountIdType() { }

	[CompilerGenerated]
	[IsReadOnly]
	public object get_ClientData() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_ClientId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_DeploymentId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_DeviceType() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_IsAccountInfoPresent() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_Platform() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_ProductId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_ProductUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Result get_ResultCode() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_SandboxId() { }

	public override object GetClientData() { }

	public override Nullable<Result> GetResultCode() { }

	[CompilerGenerated]
	public void set_AccountId(Utf8String value) { }

	[CompilerGenerated]
	public void set_AccountIdType(ExternalAccountType value) { }

	[CompilerGenerated]
	public void set_ClientData(object value) { }

	[CompilerGenerated]
	public void set_ClientId(Utf8String value) { }

	[CompilerGenerated]
	public void set_DeploymentId(Utf8String value) { }

	[CompilerGenerated]
	public void set_DeviceType(Utf8String value) { }

	[CompilerGenerated]
	public void set_IsAccountInfoPresent(bool value) { }

	[CompilerGenerated]
	public void set_Platform(Utf8String value) { }

	[CompilerGenerated]
	public void set_ProductId(Utf8String value) { }

	[CompilerGenerated]
	public void set_ProductUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_ResultCode(Result value) { }

	[CompilerGenerated]
	public void set_SandboxId(Utf8String value) { }

}

