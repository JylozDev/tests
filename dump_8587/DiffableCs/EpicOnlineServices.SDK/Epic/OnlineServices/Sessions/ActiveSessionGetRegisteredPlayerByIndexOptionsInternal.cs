namespace Epic.OnlineServices.Sessions;

internal struct ActiveSessionGetRegisteredPlayerByIndexOptionsInternal : ISettable<ActiveSessionGetRegisteredPlayerByIndexOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private uint m_PlayerIndex; //Field offset: 0x4

	public override void Dispose() { }

	public override void Set(ref ActiveSessionGetRegisteredPlayerByIndexOptions other) { }

}

