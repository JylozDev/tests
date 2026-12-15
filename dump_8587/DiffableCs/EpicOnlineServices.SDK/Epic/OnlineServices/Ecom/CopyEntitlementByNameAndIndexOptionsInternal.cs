namespace Epic.OnlineServices.Ecom;

internal struct CopyEntitlementByNameAndIndexOptionsInternal : ISettable<CopyEntitlementByNameAndIndexOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_EntitlementName; //Field offset: 0x10
	private uint m_Index; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref CopyEntitlementByNameAndIndexOptions other) { }

}

