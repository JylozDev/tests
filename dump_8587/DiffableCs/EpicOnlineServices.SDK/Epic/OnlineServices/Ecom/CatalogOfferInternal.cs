namespace Epic.OnlineServices.Ecom;

internal struct CatalogOfferInternal : IGettable<CatalogOffer>
{
	private int m_ApiVersion; //Field offset: 0x0
	private int m_ServerIndex; //Field offset: 0x4
	private IntPtr m_CatalogNamespace; //Field offset: 0x8
	private IntPtr m_Id; //Field offset: 0x10
	private IntPtr m_TitleText; //Field offset: 0x18
	private IntPtr m_DescriptionText; //Field offset: 0x20
	private IntPtr m_LongDescriptionText; //Field offset: 0x28
	private IntPtr m_TechnicalDetailsText_DEPRECATED; //Field offset: 0x30
	private IntPtr m_CurrencyCode; //Field offset: 0x38
	private Result m_PriceResult; //Field offset: 0x40
	private uint m_OriginalPrice_DEPRECATED; //Field offset: 0x44
	private uint m_CurrentPrice_DEPRECATED; //Field offset: 0x48
	private byte m_DiscountPercentage; //Field offset: 0x4C
	private long m_ExpirationTimestamp; //Field offset: 0x50
	private uint m_PurchasedCount_DEPRECATED; //Field offset: 0x58
	private int m_PurchaseLimit; //Field offset: 0x5C
	private int m_AvailableForPurchase; //Field offset: 0x60
	private ulong m_OriginalPrice64; //Field offset: 0x68
	private ulong m_CurrentPrice64; //Field offset: 0x70
	private uint m_DecimalPoint; //Field offset: 0x78
	private long m_ReleaseDateTimestamp; //Field offset: 0x80
	private long m_EffectiveDateTimestamp; //Field offset: 0x88

	public override void Get(out CatalogOffer other) { }

}

