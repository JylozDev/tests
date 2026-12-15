namespace Epic.OnlineServices.PlayerDataStorage;

internal struct ReadFileOptionsInternal : ISettable<ReadFileOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_Filename; //Field offset: 0x10
	private uint m_ReadChunkLengthBytes; //Field offset: 0x18
	private IntPtr m_ReadFileDataCallback; //Field offset: 0x20
	private IntPtr m_FileTransferProgressCallback; //Field offset: 0x28

	public override void Dispose() { }

	public override void Set(ref ReadFileOptions other) { }

}

