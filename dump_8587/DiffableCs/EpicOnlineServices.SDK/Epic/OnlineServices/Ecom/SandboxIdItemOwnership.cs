namespace Epic.OnlineServices.Ecom;

public struct SandboxIdItemOwnership
{
	[CompilerGenerated]
	private Utf8String <SandboxId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String[] <OwnedCatalogItemIds>k__BackingField; //Field offset: 0x8

	public Utf8String[] OwnedCatalogItemIds
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String SandboxId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String[] get_OwnedCatalogItemIds() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_SandboxId() { }

	[CompilerGenerated]
	public void set_OwnedCatalogItemIds(Utf8String[] value) { }

	[CompilerGenerated]
	public void set_SandboxId(Utf8String value) { }

}

