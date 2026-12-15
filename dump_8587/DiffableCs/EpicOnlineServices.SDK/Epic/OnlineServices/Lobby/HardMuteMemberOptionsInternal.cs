namespace Epic.OnlineServices.Lobby;

internal struct HardMuteMemberOptionsInternal : ISettable<HardMuteMemberOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LobbyId; //Field offset: 0x8
	private IntPtr m_LocalUserId; //Field offset: 0x10
	private IntPtr m_TargetUserId; //Field offset: 0x18
	private int m_HardMute; //Field offset: 0x20

	public override void Dispose() { }

	public override void Set(ref HardMuteMemberOptions other) { }

}

