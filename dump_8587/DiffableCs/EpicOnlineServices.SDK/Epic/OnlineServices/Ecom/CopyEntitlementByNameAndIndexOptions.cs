namespace Epic.OnlineServices.Ecom;

public struct CopyEntitlementByNameAndIndexOptions
{
	[CompilerGenerated]
	private EpicAccountId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <EntitlementName>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private uint <Index>k__BackingField; //Field offset: 0x10

	public Utf8String EntitlementName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public uint Index
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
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
	public Utf8String get_EntitlementName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_Index() { }

	[CompilerGenerated]
	[IsReadOnly]
	public EpicAccountId get_LocalUserId() { }

	[CompilerGenerated]
	public void set_EntitlementName(Utf8String value) { }

	[CompilerGenerated]
	public void set_Index(uint value) { }

	[CompilerGenerated]
	public void set_LocalUserId(EpicAccountId value) { }

}

