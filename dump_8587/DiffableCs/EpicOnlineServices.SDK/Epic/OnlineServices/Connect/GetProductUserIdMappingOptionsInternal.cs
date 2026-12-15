namespace Epic.OnlineServices.Connect;

internal struct GetProductUserIdMappingOptionsInternal : ISettable<GetProductUserIdMappingOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private ExternalAccountType m_AccountIdType; //Field offset: 0x10
	private IntPtr m_TargetProductUserId; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref GetProductUserIdMappingOptions other) { }

}

