namespace Epic.OnlineServices.Ecom;

internal struct CatalogItemInternal : IGettable<CatalogItem>
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_CatalogNamespace; //Field offset: 0x8
	private IntPtr m_Id; //Field offset: 0x10
	private IntPtr m_EntitlementName; //Field offset: 0x18
	private IntPtr m_TitleText; //Field offset: 0x20
	private IntPtr m_DescriptionText; //Field offset: 0x28
	private IntPtr m_LongDescriptionText; //Field offset: 0x30
	private IntPtr m_TechnicalDetailsText; //Field offset: 0x38
	private IntPtr m_DeveloperText; //Field offset: 0x40
	private EcomItemType m_ItemType; //Field offset: 0x48
	private long m_EntitlementEndTimestamp; //Field offset: 0x50

	public override void Get(out CatalogItem other) { }

}

