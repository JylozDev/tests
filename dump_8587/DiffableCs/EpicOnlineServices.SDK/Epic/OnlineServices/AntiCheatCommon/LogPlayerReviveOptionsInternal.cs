namespace Epic.OnlineServices.AntiCheatCommon;

internal struct LogPlayerReviveOptionsInternal : ISettable<LogPlayerReviveOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_RevivedPlayerHandle; //Field offset: 0x8
	private IntPtr m_ReviverPlayerHandle; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref LogPlayerReviveOptions other) { }

}

