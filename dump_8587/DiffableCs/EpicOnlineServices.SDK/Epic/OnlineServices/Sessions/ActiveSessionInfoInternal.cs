namespace Epic.OnlineServices.Sessions;

internal struct ActiveSessionInfoInternal : IGettable<ActiveSessionInfo>
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_SessionName; //Field offset: 0x8
	private IntPtr m_LocalUserId; //Field offset: 0x10
	private OnlineSessionState m_State; //Field offset: 0x18
	private IntPtr m_SessionDetails; //Field offset: 0x20

	public override void Get(out ActiveSessionInfo other) { }

}

