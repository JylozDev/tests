namespace Epic.OnlineServices.Sessions;

internal struct SessionDetailsInfoInternal : IGettable<SessionDetailsInfo>
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_SessionId; //Field offset: 0x8
	private IntPtr m_HostAddress; //Field offset: 0x10
	private uint m_NumOpenPublicConnections; //Field offset: 0x18
	private IntPtr m_Settings; //Field offset: 0x20
	private IntPtr m_OwnerUserId; //Field offset: 0x28
	private IntPtr m_OwnerServerClientId; //Field offset: 0x30

	public override void Get(out SessionDetailsInfo other) { }

}

