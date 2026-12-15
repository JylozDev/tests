namespace Epic.OnlineServices.P2P;

internal struct SetPortRangeOptionsInternal : ISettable<SetPortRangeOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private ushort m_Port; //Field offset: 0x4
	private ushort m_MaxAdditionalPortsToTry; //Field offset: 0x6

	public override void Dispose() { }

	public override void Set(ref SetPortRangeOptions other) { }

}

