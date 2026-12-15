namespace Epic.OnlineServices.Connect;

public struct ExternalAccountInfo
{
	[CompilerGenerated]
	private ProductUserId <ProductUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <DisplayName>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Utf8String <AccountId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ExternalAccountType <AccountIdType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Nullable<DateTimeOffset> <LastLoginTime>k__BackingField; //Field offset: 0x20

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

	public Utf8String DisplayName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Nullable<DateTimeOffset> LastLoginTime
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 21
		[CompilerGenerated]
		 set { } //Length: 18
	}

	public ProductUserId ProductUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_AccountId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ExternalAccountType get_AccountIdType() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_DisplayName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<DateTimeOffset> get_LastLoginTime() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_ProductUserId() { }

	[CompilerGenerated]
	public void set_AccountId(Utf8String value) { }

	[CompilerGenerated]
	public void set_AccountIdType(ExternalAccountType value) { }

	[CompilerGenerated]
	public void set_DisplayName(Utf8String value) { }

	[CompilerGenerated]
	public void set_LastLoginTime(Nullable<DateTimeOffset> value) { }

	[CompilerGenerated]
	public void set_ProductUserId(ProductUserId value) { }

}

