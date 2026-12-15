namespace Epic.OnlineServices.UserInfo;

internal struct CopyBestDisplayNameOptionsInternal : ISettable<CopyBestDisplayNameOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_TargetUserId; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref CopyBestDisplayNameOptions other) { }

}

