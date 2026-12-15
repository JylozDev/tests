namespace Epic.OnlineServices.Stats;

internal struct CopyStatByNameOptionsInternal : ISettable<CopyStatByNameOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_TargetUserId; //Field offset: 0x8
	private IntPtr m_Name; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref CopyStatByNameOptions other) { }

}

