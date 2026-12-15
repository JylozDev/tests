namespace Epic.OnlineServices.Ecom;

public struct CopyItemReleaseByIndexOptions
{
	[CompilerGenerated]
	private EpicAccountId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <ItemId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private uint <ReleaseIndex>k__BackingField; //Field offset: 0x10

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

	public uint ReleaseIndex
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_ItemId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public EpicAccountId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_ReleaseIndex() { }

	[CompilerGenerated]
	public void set_ItemId(Utf8String value) { }

	[CompilerGenerated]
	public void set_LocalUserId(EpicAccountId value) { }

	[CompilerGenerated]
	public void set_ReleaseIndex(uint value) { }

}

