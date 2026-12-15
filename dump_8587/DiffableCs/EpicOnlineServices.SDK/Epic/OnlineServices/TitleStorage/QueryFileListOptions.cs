namespace Epic.OnlineServices.TitleStorage;

public struct QueryFileListOptions
{
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String[] <ListOfTags>k__BackingField; //Field offset: 0x8

	public Utf8String[] ListOfTags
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
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String[] get_ListOfTags() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LocalUserId() { }

	[CompilerGenerated]
	public void set_ListOfTags(Utf8String[] value) { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

}

