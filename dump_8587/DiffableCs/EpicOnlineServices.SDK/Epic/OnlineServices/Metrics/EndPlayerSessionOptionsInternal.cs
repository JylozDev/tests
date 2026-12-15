namespace Epic.OnlineServices.Metrics;

internal struct EndPlayerSessionOptionsInternal : ISettable<EndPlayerSessionOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private MetricsAccountIdType m_AccountIdType; //Field offset: 0x4
	private EndPlayerSessionOptionsAccountIdInternal m_AccountId; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref EndPlayerSessionOptions other) { }

}

