namespace Epic.OnlineServices.Sessions;

internal struct CreateSessionSearchOptionsInternal : ISettable<CreateSessionSearchOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private uint m_MaxSearchResults; //Field offset: 0x4

	public override void Dispose() { }

	public override void Set(ref CreateSessionSearchOptions other) { }

}

