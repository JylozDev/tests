namespace Epic.OnlineServices.RTCAdmin;

public struct UserToken
{
	[CompilerGenerated]
	private ProductUserId <ProductUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <Token>k__BackingField; //Field offset: 0x8

	public ProductUserId ProductUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Utf8String Token
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_ProductUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_Token() { }

	[CompilerGenerated]
	public void set_ProductUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_Token(Utf8String value) { }

}

