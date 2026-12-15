namespace Epic.OnlineServices.Stats;

internal struct IngestStatOptionsInternal : ISettable<IngestStatOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_Stats; //Field offset: 0x10
	private uint m_StatsCount; //Field offset: 0x18
	private IntPtr m_TargetUserId; //Field offset: 0x20

	public override void Dispose() { }

	public override void Set(ref IngestStatOptions other) { }

}

