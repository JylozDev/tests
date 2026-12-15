namespace Epic.OnlineServices.Sessions;

internal struct RejectInviteOptionsInternal : ISettable<RejectInviteOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_InviteId; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref RejectInviteOptions other) { }

}

