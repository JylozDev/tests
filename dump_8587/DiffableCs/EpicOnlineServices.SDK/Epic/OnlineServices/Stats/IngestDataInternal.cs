namespace Epic.OnlineServices.Stats;

internal struct IngestDataInternal : ISettable<IngestData>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_StatName; //Field offset: 0x8
	private int m_IngestAmount; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref IngestData other) { }

}

