namespace Epic.OnlineServices.AntiCheatServer;

internal struct SetClientNetworkStateOptionsInternal : ISettable<SetClientNetworkStateOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_ClientHandle; //Field offset: 0x8
	private int m_IsNetworkActive; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref SetClientNetworkStateOptions other) { }

}

