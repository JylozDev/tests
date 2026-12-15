namespace Epic.OnlineServices.Mods;

internal struct CopyModInfoOptionsInternal : ISettable<CopyModInfoOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private ModEnumerationType m_Type; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref CopyModInfoOptions other) { }

}

