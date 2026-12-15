namespace Epic.OnlineServices.Stats;

internal struct CopyStatByIndexOptionsInternal : ISettable<CopyStatByIndexOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_TargetUserId; //Field offset: 0x8
	private uint m_StatIndex; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref CopyStatByIndexOptions other) { }

}

