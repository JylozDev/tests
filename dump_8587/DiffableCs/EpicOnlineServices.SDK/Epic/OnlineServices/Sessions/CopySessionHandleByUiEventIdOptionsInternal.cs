namespace Epic.OnlineServices.Sessions;

internal struct CopySessionHandleByUiEventIdOptionsInternal : ISettable<CopySessionHandleByUiEventIdOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private ulong m_UiEventId; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref CopySessionHandleByUiEventIdOptions other) { }

}

