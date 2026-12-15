namespace Epic.OnlineServices.Ecom;

public struct CopyItemImageInfoByIndexOptions
{
	[CompilerGenerated]
	private EpicAccountId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <ItemId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private uint <ImageInfoIndex>k__BackingField; //Field offset: 0x10

	public uint ImageInfoIndex
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String ItemId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public EpicAccountId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_ImageInfoIndex() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_ItemId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public EpicAccountId get_LocalUserId() { }

	[CompilerGenerated]
	public void set_ImageInfoIndex(uint value) { }

	[CompilerGenerated]
	public void set_ItemId(Utf8String value) { }

	[CompilerGenerated]
	public void set_LocalUserId(EpicAccountId value) { }

}

