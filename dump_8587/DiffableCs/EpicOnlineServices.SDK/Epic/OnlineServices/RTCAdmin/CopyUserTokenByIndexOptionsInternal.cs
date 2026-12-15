namespace Epic.OnlineServices.RTCAdmin;

internal struct CopyUserTokenByIndexOptionsInternal : ISettable<CopyUserTokenByIndexOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private uint m_UserTokenIndex; //Field offset: 0x4
	private uint m_QueryId; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref CopyUserTokenByIndexOptions other) { }

}

