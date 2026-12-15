namespace Epic.OnlineServices.Ecom;

internal struct QueryOffersOptionsInternal : ISettable<QueryOffersOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_OverrideCatalogNamespace; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref QueryOffersOptions other) { }

}

