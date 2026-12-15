namespace Epic.OnlineServices.PlayerDataStorage;

public struct WriteFileOptions
{
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <Filename>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private uint <ChunkLengthBytes>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private OnWriteFileDataCallback <WriteFileDataCallback>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private OnFileTransferProgressCallback <FileTransferProgressCallback>k__BackingField; //Field offset: 0x20

	public uint ChunkLengthBytes
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String Filename
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public OnFileTransferProgressCallback FileTransferProgressCallback
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ProductUserId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public OnWriteFileDataCallback WriteFileDataCallback
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_ChunkLengthBytes() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_Filename() { }

	[CompilerGenerated]
	[IsReadOnly]
	public OnFileTransferProgressCallback get_FileTransferProgressCallback() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public OnWriteFileDataCallback get_WriteFileDataCallback() { }

	[CompilerGenerated]
	public void set_ChunkLengthBytes(uint value) { }

	[CompilerGenerated]
	public void set_Filename(Utf8String value) { }

	[CompilerGenerated]
	public void set_FileTransferProgressCallback(OnFileTransferProgressCallback value) { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_WriteFileDataCallback(OnWriteFileDataCallback value) { }

}

