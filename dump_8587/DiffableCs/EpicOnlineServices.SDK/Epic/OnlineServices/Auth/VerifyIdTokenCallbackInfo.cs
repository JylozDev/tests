namespace Epic.OnlineServices.Auth;

public struct VerifyIdTokenCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	private Result <ResultCode>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private object <ClientData>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Utf8String <ApplicationId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Utf8String <ClientId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Utf8String <ProductId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Utf8String <SandboxId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Utf8String <DeploymentId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Utf8String <DisplayName>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <IsExternalAccountInfoPresent>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private ExternalAccountType <ExternalAccountIdType>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private Utf8String <ExternalAccountId>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private Utf8String <ExternalAccountDisplayName>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private Utf8String <Platform>k__BackingField; //Field offset: 0x58

	public Utf8String ApplicationId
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

	public Utf8String DisplayName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String ExternalAccountDisplayName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String ExternalAccountId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ExternalAccountType ExternalAccountIdType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsExternalAccountInfoPresent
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
	public Utf8String get_ApplicationId() { }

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
	public Utf8String get_DisplayName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_ExternalAccountDisplayName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_ExternalAccountId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ExternalAccountType get_ExternalAccountIdType() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_IsExternalAccountInfoPresent() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_Platform() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_ProductId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Result get_ResultCode() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_SandboxId() { }

	public override object GetClientData() { }

	public override Nullable<Result> GetResultCode() { }

	[CompilerGenerated]
	public void set_ApplicationId(Utf8String value) { }

	[CompilerGenerated]
	public void set_ClientData(object value) { }

	[CompilerGenerated]
	public void set_ClientId(Utf8String value) { }

	[CompilerGenerated]
	public void set_DeploymentId(Utf8String value) { }

	[CompilerGenerated]
	public void set_DisplayName(Utf8String value) { }

	[CompilerGenerated]
	public void set_ExternalAccountDisplayName(Utf8String value) { }

	[CompilerGenerated]
	public void set_ExternalAccountId(Utf8String value) { }

	[CompilerGenerated]
	public void set_ExternalAccountIdType(ExternalAccountType value) { }

	[CompilerGenerated]
	public void set_IsExternalAccountInfoPresent(bool value) { }

	[CompilerGenerated]
	public void set_Platform(Utf8String value) { }

	[CompilerGenerated]
	public void set_ProductId(Utf8String value) { }

	[CompilerGenerated]
	public void set_ResultCode(Result value) { }

	[CompilerGenerated]
	public void set_SandboxId(Utf8String value) { }

}

