namespace Epic.OnlineServices.AntiCheatClient;

internal struct RegisterPeerOptionsInternal : ISettable<RegisterPeerOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_PeerHandle; //Field offset: 0x8
	private AntiCheatCommonClientType m_ClientType; //Field offset: 0x10
	private AntiCheatCommonClientPlatform m_ClientPlatform; //Field offset: 0x14
	private uint m_AuthenticationTimeout; //Field offset: 0x18
	private IntPtr m_AccountId_DEPRECATED; //Field offset: 0x20
	private IntPtr m_IpAddress; //Field offset: 0x28
	private IntPtr m_PeerProductUserId; //Field offset: 0x30

	public override void Dispose() { }

	public override void Set(ref RegisterPeerOptions other) { }

}

