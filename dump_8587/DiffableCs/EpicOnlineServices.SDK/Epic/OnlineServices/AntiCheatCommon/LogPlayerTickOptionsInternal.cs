namespace Epic.OnlineServices.AntiCheatCommon;

internal struct LogPlayerTickOptionsInternal : ISettable<LogPlayerTickOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_PlayerHandle; //Field offset: 0x8
	private IntPtr m_PlayerPosition; //Field offset: 0x10
	private IntPtr m_PlayerViewRotation; //Field offset: 0x18
	private int m_IsPlayerViewZoomed; //Field offset: 0x20
	private float m_PlayerHealth; //Field offset: 0x24
	private AntiCheatCommonPlayerMovementState m_PlayerMovementState; //Field offset: 0x28
	private IntPtr m_PlayerViewPosition; //Field offset: 0x30

	public override void Dispose() { }

	public override void Set(ref LogPlayerTickOptions other) { }

}

