namespace Epic.OnlineServices.AntiCheatServer;

internal struct RegisterClientOptionsInternal : ISettable<RegisterClientOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_ClientHandle; //Field offset: 0x8
	private AntiCheatCommonClientType m_ClientType; //Field offset: 0x10
	private AntiCheatCommonClientPlatform m_ClientPlatform; //Field offset: 0x14
	private IntPtr m_AccountId_DEPRECATED; //Field offset: 0x18
	private IntPtr m_IpAddress; //Field offset: 0x20
	private IntPtr m_UserId; //Field offset: 0x28
	private AntiCheatCommonClientSystemConfig m_RequiredSystemConfig; //Field offset: 0x30
	private int m_Reserved02; //Field offset: 0x34

	public override void Dispose() { }

	public override void Set(ref RegisterClientOptions other) { }

}

