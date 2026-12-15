namespace Epic.OnlineServices.Sessions;

internal struct JoinSessionOptionsInternal : ISettable<JoinSessionOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_SessionName; //Field offset: 0x8
	private IntPtr m_SessionHandle; //Field offset: 0x10
	private IntPtr m_LocalUserId; //Field offset: 0x18
	private int m_PresenceEnabled; //Field offset: 0x20

	public override void Dispose() { }

	public override void Set(ref JoinSessionOptions other) { }

}

