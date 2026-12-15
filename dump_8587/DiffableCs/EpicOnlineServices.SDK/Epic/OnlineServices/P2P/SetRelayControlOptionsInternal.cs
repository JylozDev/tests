namespace Epic.OnlineServices.P2P;

internal struct SetRelayControlOptionsInternal : ISettable<SetRelayControlOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private RelayControl m_RelayControl; //Field offset: 0x4

	public override void Dispose() { }

	public override void Set(ref SetRelayControlOptions other) { }

}

