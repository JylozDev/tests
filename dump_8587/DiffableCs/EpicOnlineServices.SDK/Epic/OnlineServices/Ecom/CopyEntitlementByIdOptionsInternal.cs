namespace Epic.OnlineServices.Ecom;

internal struct CopyEntitlementByIdOptionsInternal : ISettable<CopyEntitlementByIdOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_EntitlementId; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref CopyEntitlementByIdOptions other) { }

}

