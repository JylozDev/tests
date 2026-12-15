namespace Epic.OnlineServices.Ecom;

public struct CheckoutOptions
{
	[CompilerGenerated]
	private EpicAccountId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <OverrideCatalogNamespace>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private CheckoutEntry[] <Entries>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private CheckoutOrientation <PreferredOrientation>k__BackingField; //Field offset: 0x18

	public CheckoutEntry[] Entries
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

	public Utf8String OverrideCatalogNamespace
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CheckoutOrientation PreferredOrientation
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public CheckoutEntry[] get_Entries() { }

	[CompilerGenerated]
	[IsReadOnly]
	public EpicAccountId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_OverrideCatalogNamespace() { }

	[CompilerGenerated]
	[IsReadOnly]
	public CheckoutOrientation get_PreferredOrientation() { }

	[CompilerGenerated]
	public void set_Entries(CheckoutEntry[] value) { }

	[CompilerGenerated]
	public void set_LocalUserId(EpicAccountId value) { }

	[CompilerGenerated]
	public void set_OverrideCatalogNamespace(Utf8String value) { }

	[CompilerGenerated]
	public void set_PreferredOrientation(CheckoutOrientation value) { }

}

