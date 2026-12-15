namespace Epic.OnlineServices.Connect;

internal struct QueryProductUserIdMappingsOptionsInternal : ISettable<QueryProductUserIdMappingsOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private ExternalAccountType m_AccountIdType_DEPRECATED; //Field offset: 0x10
	private IntPtr m_ProductUserIds; //Field offset: 0x18
	private uint m_ProductUserIdCount; //Field offset: 0x20

	public override void Dispose() { }

	public override void Set(ref QueryProductUserIdMappingsOptions other) { }

}

