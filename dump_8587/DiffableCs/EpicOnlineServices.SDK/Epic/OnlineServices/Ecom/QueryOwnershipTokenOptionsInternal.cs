namespace Epic.OnlineServices.Ecom;

internal struct QueryOwnershipTokenOptionsInternal : ISettable<QueryOwnershipTokenOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_CatalogItemIds; //Field offset: 0x10
	private uint m_CatalogItemIdCount; //Field offset: 0x18
	private IntPtr m_CatalogNamespace; //Field offset: 0x20

	public override void Dispose() { }

	public override void Set(ref QueryOwnershipTokenOptions other) { }

}

