namespace Epic.OnlineServices.Ecom;

public struct Entitlement
{
	[CompilerGenerated]
	private Utf8String <EntitlementName>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <EntitlementId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Utf8String <CatalogItemId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <ServerIndex>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <Redeemed>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private long <EndTimestamp>k__BackingField; //Field offset: 0x20

	public Utf8String CatalogItemId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public long EndTimestamp
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Utf8String EntitlementId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String EntitlementName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool Redeemed
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int ServerIndex
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_CatalogItemId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public long get_EndTimestamp() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_EntitlementId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_EntitlementName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_Redeemed() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_ServerIndex() { }

	[CompilerGenerated]
	public void set_CatalogItemId(Utf8String value) { }

	[CompilerGenerated]
	public void set_EndTimestamp(long value) { }

	[CompilerGenerated]
	public void set_EntitlementId(Utf8String value) { }

	[CompilerGenerated]
	public void set_EntitlementName(Utf8String value) { }

	[CompilerGenerated]
	public void set_Redeemed(bool value) { }

	[CompilerGenerated]
	public void set_ServerIndex(int value) { }

}

