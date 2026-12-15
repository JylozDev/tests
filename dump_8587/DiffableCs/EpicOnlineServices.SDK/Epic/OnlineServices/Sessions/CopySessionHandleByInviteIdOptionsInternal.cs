namespace Epic.OnlineServices.Sessions;

internal struct CopySessionHandleByInviteIdOptionsInternal : ISettable<CopySessionHandleByInviteIdOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_InviteId; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref CopySessionHandleByInviteIdOptions other) { }

}

