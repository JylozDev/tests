namespace Epic.OnlineServices.Stats;

internal struct QueryStatsOptionsInternal : ISettable<QueryStatsOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private long m_StartTime; //Field offset: 0x10
	private long m_EndTime; //Field offset: 0x18
	private IntPtr m_StatNames; //Field offset: 0x20
	private uint m_StatNamesCount; //Field offset: 0x28
	private IntPtr m_TargetUserId; //Field offset: 0x30

	public override void Dispose() { }

	public override void Set(ref QueryStatsOptions other) { }

}

