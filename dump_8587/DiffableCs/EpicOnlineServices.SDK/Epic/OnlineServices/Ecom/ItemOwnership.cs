namespace Epic.OnlineServices.Ecom;

public struct ItemOwnership
{
	[CompilerGenerated]
	private Utf8String <Id>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private OwnershipStatus <OwnershipStatus>k__BackingField; //Field offset: 0x8

	public Utf8String Id
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public OwnershipStatus OwnershipStatus
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_Id() { }

	[CompilerGenerated]
	[IsReadOnly]
	public OwnershipStatus get_OwnershipStatus() { }

	[CompilerGenerated]
	public void set_Id(Utf8String value) { }

	[CompilerGenerated]
	public void set_OwnershipStatus(OwnershipStatus value) { }

}

