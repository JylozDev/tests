namespace Epic.OnlineServices.Ecom;

internal struct QueryEntitlementsOptionsInternal : ISettable<QueryEntitlementsOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_EntitlementNames; //Field offset: 0x10
	private uint m_EntitlementNameCount; //Field offset: 0x18
	private int m_IncludeRedeemed; //Field offset: 0x1C
	private IntPtr m_OverrideCatalogNamespace; //Field offset: 0x20

	public override void Dispose() { }

	public override void Set(ref QueryEntitlementsOptions other) { }

}

