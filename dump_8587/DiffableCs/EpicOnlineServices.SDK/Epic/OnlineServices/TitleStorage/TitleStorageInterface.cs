namespace Epic.OnlineServices.TitleStorage;

public sealed class TitleStorageInterface : Handle
{
	public const int COPYFILEMETADATAATINDEXOPTIONS_API_LATEST = 1; //Field offset: 0x0
	public const int COPYFILEMETADATAATINDEX_API_LATEST = 1; //Field offset: 0x0
	public const int COPYFILEMETADATABYFILENAMEOPTIONS_API_LATEST = 1; //Field offset: 0x0
	public const int COPYFILEMETADATABYFILENAME_API_LATEST = 1; //Field offset: 0x0
	public const int DELETECACHEOPTIONS_API_LATEST = 1; //Field offset: 0x0
	public const int DELETECACHE_API_LATEST = 1; //Field offset: 0x0
	public const int FILEMETADATA_API_LATEST = 2; //Field offset: 0x0
	public const int FILENAME_MAX_LENGTH_BYTES = 64; //Field offset: 0x0
	public const int GETFILEMETADATACOUNTOPTIONS_API_LATEST = 1; //Field offset: 0x0
	public const int GETFILEMETADATACOUNT_API_LATEST = 1; //Field offset: 0x0
	public const int QUERYFILELISTOPTIONS_API_LATEST = 1; //Field offset: 0x0
	public const int QUERYFILELIST_API_LATEST = 1; //Field offset: 0x0
	public const int QUERYFILEOPTIONS_API_LATEST = 1; //Field offset: 0x0
	public const int QUERYFILE_API_LATEST = 1; //Field offset: 0x0
	public const int READFILEOPTIONS_API_LATEST = 2; //Field offset: 0x0
	public const int READFILE_API_LATEST = 2; //Field offset: 0x0

	public TitleStorageInterface() { }

	public TitleStorageInterface(IntPtr innerHandle) { }

	public Result CopyFileMetadataAtIndex(ref CopyFileMetadataAtIndexOptions options, out Nullable<FileMetadata>& outMetadata) { }

	public Result CopyFileMetadataByFilename(ref CopyFileMetadataByFilenameOptions options, out Nullable<FileMetadata>& outMetadata) { }

	public Result DeleteCache(ref DeleteCacheOptions options, object clientData, OnDeleteCacheCompleteCallback completionCallback) { }

	public uint GetFileMetadataCount(ref GetFileMetadataCountOptions options) { }

	public void QueryFile(ref QueryFileOptions options, object clientData, OnQueryFileCompleteCallback completionCallback) { }

	public void QueryFileList(ref QueryFileListOptions options, object clientData, OnQueryFileListCompleteCallback completionCallback) { }

	public TitleStorageFileTransferRequest ReadFile(ref ReadFileOptions options, object clientData, OnReadFileCompleteCallback completionCallback) { }

}

