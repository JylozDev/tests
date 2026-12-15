namespace Epic.OnlineServices.Ecom;

public struct CatalogOffer
{
	[CompilerGenerated]
	private int <ServerIndex>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <CatalogNamespace>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Utf8String <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Utf8String <TitleText>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Utf8String <DescriptionText>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Utf8String <LongDescriptionText>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Utf8String <TechnicalDetailsText_DEPRECATED>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Utf8String <CurrencyCode>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Result <PriceResult>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private uint <OriginalPrice_DEPRECATED>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private uint <CurrentPrice_DEPRECATED>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private byte <DiscountPercentage>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private long <ExpirationTimestamp>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private uint <PurchasedCount_DEPRECATED>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private int <PurchaseLimit>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	private bool <AvailableForPurchase>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private ulong <OriginalPrice64>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private ulong <CurrentPrice64>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private uint <DecimalPoint>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private long <ReleaseDateTimestamp>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private long <EffectiveDateTimestamp>k__BackingField; //Field offset: 0x88

	public bool AvailableForPurchase
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String CatalogNamespace
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String CurrencyCode
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public uint CurrentPrice_DEPRECATED
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ulong CurrentPrice64
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public uint DecimalPoint
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String DescriptionText
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public byte DiscountPercentage
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public long EffectiveDateTimestamp
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public long ExpirationTimestamp
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Utf8String Id
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String LongDescriptionText
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public uint OriginalPrice_DEPRECATED
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ulong OriginalPrice64
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Result PriceResult
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public uint PurchasedCount_DEPRECATED
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int PurchaseLimit
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public long ReleaseDateTimestamp
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int ServerIndex
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
		[CompilerGenerated]
		 set { } //Length: 3
	}

	public Utf8String TechnicalDetailsText_DEPRECATED
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String TitleText
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_AvailableForPurchase() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_CatalogNamespace() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_CurrencyCode() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_CurrentPrice_DEPRECATED() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_CurrentPrice64() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_DecimalPoint() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_DescriptionText() { }

	[CompilerGenerated]
	[IsReadOnly]
	public byte get_DiscountPercentage() { }

	[CompilerGenerated]
	[IsReadOnly]
	public long get_EffectiveDateTimestamp() { }

	[CompilerGenerated]
	[IsReadOnly]
	public long get_ExpirationTimestamp() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_Id() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_LongDescriptionText() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_OriginalPrice_DEPRECATED() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_OriginalPrice64() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Result get_PriceResult() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_PurchasedCount_DEPRECATED() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_PurchaseLimit() { }

	[CompilerGenerated]
	[IsReadOnly]
	public long get_ReleaseDateTimestamp() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_ServerIndex() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_TechnicalDetailsText_DEPRECATED() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_TitleText() { }

	[CompilerGenerated]
	public void set_AvailableForPurchase(bool value) { }

	[CompilerGenerated]
	public void set_CatalogNamespace(Utf8String value) { }

	[CompilerGenerated]
	public void set_CurrencyCode(Utf8String value) { }

	[CompilerGenerated]
	public void set_CurrentPrice_DEPRECATED(uint value) { }

	[CompilerGenerated]
	public void set_CurrentPrice64(ulong value) { }

	[CompilerGenerated]
	public void set_DecimalPoint(uint value) { }

	[CompilerGenerated]
	public void set_DescriptionText(Utf8String value) { }

	[CompilerGenerated]
	public void set_DiscountPercentage(byte value) { }

	[CompilerGenerated]
	public void set_EffectiveDateTimestamp(long value) { }

	[CompilerGenerated]
	public void set_ExpirationTimestamp(long value) { }

	[CompilerGenerated]
	public void set_Id(Utf8String value) { }

	[CompilerGenerated]
	public void set_LongDescriptionText(Utf8String value) { }

	[CompilerGenerated]
	public void set_OriginalPrice_DEPRECATED(uint value) { }

	[CompilerGenerated]
	public void set_OriginalPrice64(ulong value) { }

	[CompilerGenerated]
	public void set_PriceResult(Result value) { }

	[CompilerGenerated]
	public void set_PurchasedCount_DEPRECATED(uint value) { }

	[CompilerGenerated]
	public void set_PurchaseLimit(int value) { }

	[CompilerGenerated]
	public void set_ReleaseDateTimestamp(long value) { }

	[CompilerGenerated]
	public void set_ServerIndex(int value) { }

	[CompilerGenerated]
	public void set_TechnicalDetailsText_DEPRECATED(Utf8String value) { }

	[CompilerGenerated]
	public void set_TitleText(Utf8String value) { }

}

