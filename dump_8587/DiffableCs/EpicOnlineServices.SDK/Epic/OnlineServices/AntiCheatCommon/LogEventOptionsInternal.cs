namespace Epic.OnlineServices.AntiCheatCommon;

internal struct LogEventOptionsInternal : ISettable<LogEventOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_ClientHandle; //Field offset: 0x8
	private uint m_EventId; //Field offset: 0x10
	private uint m_ParamsCount; //Field offset: 0x14
	private IntPtr m_Params; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref LogEventOptions other) { }

}

