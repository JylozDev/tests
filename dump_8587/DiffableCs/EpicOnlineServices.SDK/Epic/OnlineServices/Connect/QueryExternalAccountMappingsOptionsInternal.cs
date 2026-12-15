namespace Epic.OnlineServices.Connect;

internal struct QueryExternalAccountMappingsOptionsInternal : ISettable<QueryExternalAccountMappingsOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private ExternalAccountType m_AccountIdType; //Field offset: 0x10
	private IntPtr m_ExternalAccountIds; //Field offset: 0x18
	private uint m_ExternalAccountIdCount; //Field offset: 0x20

	public override void Dispose() { }

	public override void Set(ref QueryExternalAccountMappingsOptions other) { }

}

