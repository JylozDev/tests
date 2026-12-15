namespace Epic.OnlineServices.Connect;

public struct IdToken
{
	[CompilerGenerated]
	private ProductUserId <ProductUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <JsonWebToken>k__BackingField; //Field offset: 0x8

	public Utf8String JsonWebToken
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
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_JsonWebToken() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_ProductUserId() { }

	[CompilerGenerated]
	public void set_JsonWebToken(Utf8String value) { }

	[CompilerGenerated]
	public void set_ProductUserId(ProductUserId value) { }

}

