namespace Epic.OnlineServices.PlayerDataStorage;

internal struct DeleteFileOptionsInternal : ISettable<DeleteFileOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_Filename; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref DeleteFileOptions other) { }

}

