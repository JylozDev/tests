namespace Epic.OnlineServices.Ecom;

internal struct CopyLastRedeemEntitlementsResultByIndexOptionsInternal : ISettable<CopyLastRedeemEntitlementsResultByIndexOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private uint m_EntitlementIndex; //Field offset: 0x10
	private RedeemEntitlementsResultListType m_ResultType; //Field offset: 0x14

	public override void Dispose() { }

	public override void Set(ref CopyLastRedeemEntitlementsResultByIndexOptions other) { }

}

