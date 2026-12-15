namespace Epic.OnlineServices.AntiCheatServer;

internal struct BeginSessionOptionsInternal : ISettable<BeginSessionOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private uint m_RegisterTimeoutSeconds; //Field offset: 0x4
	private IntPtr m_ServerName; //Field offset: 0x8
	private int m_EnableGameplayData; //Field offset: 0x10
	private IntPtr m_LocalUserId; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref BeginSessionOptions other) { }

}

