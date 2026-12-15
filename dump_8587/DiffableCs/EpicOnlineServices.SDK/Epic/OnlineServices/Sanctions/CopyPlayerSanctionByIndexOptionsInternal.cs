namespace Epic.OnlineServices.Sanctions;

internal struct CopyPlayerSanctionByIndexOptionsInternal : ISettable<CopyPlayerSanctionByIndexOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_TargetUserId; //Field offset: 0x8
	private uint m_SanctionIndex; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref CopyPlayerSanctionByIndexOptions other) { }

}

