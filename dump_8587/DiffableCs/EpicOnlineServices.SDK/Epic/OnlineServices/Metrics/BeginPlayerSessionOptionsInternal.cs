namespace Epic.OnlineServices.Metrics;

internal struct BeginPlayerSessionOptionsInternal : ISettable<BeginPlayerSessionOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private MetricsAccountIdType m_AccountIdType; //Field offset: 0x4
	private BeginPlayerSessionOptionsAccountIdInternal m_AccountId; //Field offset: 0x8
	private IntPtr m_DisplayName; //Field offset: 0x10
	private UserControllerType m_ControllerType; //Field offset: 0x18
	private IntPtr m_ServerIp; //Field offset: 0x20
	private IntPtr m_GameSessionId; //Field offset: 0x28

	public override void Dispose() { }

	public override void Set(ref BeginPlayerSessionOptions other) { }

}

