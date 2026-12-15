namespace Epic.OnlineServices.Ecom;

internal struct CheckoutOptionsInternal : ISettable<CheckoutOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_OverrideCatalogNamespace; //Field offset: 0x10
	private uint m_EntryCount; //Field offset: 0x18
	private IntPtr m_Entries; //Field offset: 0x20
	private CheckoutOrientation m_PreferredOrientation; //Field offset: 0x28

	public override void Dispose() { }

	public override void Set(ref CheckoutOptions other) { }

}

