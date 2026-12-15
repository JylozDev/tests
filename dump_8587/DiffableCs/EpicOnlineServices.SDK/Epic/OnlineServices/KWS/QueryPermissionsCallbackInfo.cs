namespace Epic.OnlineServices.KWS;

public struct QueryPermissionsCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	private Result <ResultCode>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private object <ClientData>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Utf8String <KWSUserId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Utf8String <DateOfBirth>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsMinor>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Utf8String <ParentEmail>k__BackingField; //Field offset: 0x30

	public object ClientData
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String DateOfBirth
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool IsMinor
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String KWSUserId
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

	public Utf8String ParentEmail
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

	[CompilerGenerated]
	[IsReadOnly]
	public object get_ClientData() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_DateOfBirth() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_IsMinor() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_KWSUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_ParentEmail() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Result get_ResultCode() { }

	public override object GetClientData() { }

	public override Nullable<Result> GetResultCode() { }

	[CompilerGenerated]
	public void set_ClientData(object value) { }

	[CompilerGenerated]
	public void set_DateOfBirth(Utf8String value) { }

	[CompilerGenerated]
	public void set_IsMinor(bool value) { }

	[CompilerGenerated]
	public void set_KWSUserId(Utf8String value) { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_ParentEmail(Utf8String value) { }

	[CompilerGenerated]
	public void set_ResultCode(Result value) { }

}

