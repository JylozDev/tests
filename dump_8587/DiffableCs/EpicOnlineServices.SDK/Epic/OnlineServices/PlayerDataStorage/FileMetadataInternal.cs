namespace Epic.OnlineServices.PlayerDataStorage;

internal struct FileMetadataInternal : IGettable<FileMetadata>
{
	private int m_ApiVersion; //Field offset: 0x0
	private uint m_FileSizeBytes; //Field offset: 0x4
	private IntPtr m_MD5Hash; //Field offset: 0x8
	private IntPtr m_Filename; //Field offset: 0x10
	private long m_LastModifiedTime; //Field offset: 0x18
	private uint m_UnencryptedDataSizeBytes; //Field offset: 0x20

	public override void Get(out FileMetadata other) { }

}

