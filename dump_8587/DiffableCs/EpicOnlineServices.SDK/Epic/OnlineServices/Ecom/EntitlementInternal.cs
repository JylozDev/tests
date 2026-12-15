namespace Epic.OnlineServices.Ecom;

internal struct EntitlementInternal : IGettable<Entitlement>
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_EntitlementName; //Field offset: 0x8
	private IntPtr m_EntitlementId; //Field offset: 0x10
	private IntPtr m_CatalogItemId; //Field offset: 0x18
	private int m_ServerIndex; //Field offset: 0x20
	private int m_Redeemed; //Field offset: 0x24
	private long m_EndTimestamp; //Field offset: 0x28

	public override void Get(out Entitlement other) { }

}

