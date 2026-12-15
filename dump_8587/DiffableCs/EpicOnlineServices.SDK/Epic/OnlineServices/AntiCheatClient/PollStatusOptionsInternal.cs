namespace Epic.OnlineServices.AntiCheatClient;

internal struct PollStatusOptionsInternal : ISettable<PollStatusOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private uint m_OutMessageLength; //Field offset: 0x4

	public override void Dispose() { }

	public override void Set(ref PollStatusOptions other) { }

}

