namespace Epic.OnlineServices.Ecom;

internal struct RedeemEntitlementsOptionsInternal : ISettable<RedeemEntitlementsOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private uint m_EntitlementIdCount; //Field offset: 0x10
	private IntPtr m_EntitlementIds; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref RedeemEntitlementsOptions other) { }

}

