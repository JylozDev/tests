namespace Epic.OnlineServices.Sessions;

internal struct SendInviteOptionsInternal : ISettable<SendInviteOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_SessionName; //Field offset: 0x8
	private IntPtr m_LocalUserId; //Field offset: 0x10
	private IntPtr m_TargetUserId; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref SendInviteOptions other) { }

}

