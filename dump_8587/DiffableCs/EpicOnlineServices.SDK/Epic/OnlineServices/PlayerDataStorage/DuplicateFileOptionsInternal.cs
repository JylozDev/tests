namespace Epic.OnlineServices.PlayerDataStorage;

internal struct DuplicateFileOptionsInternal : ISettable<DuplicateFileOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_SourceFilename; //Field offset: 0x10
	private IntPtr m_DestinationFilename; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref DuplicateFileOptions other) { }

}

