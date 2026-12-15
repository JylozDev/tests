namespace Epic.OnlineServices.PlayerDataStorage;

public struct FileMetadata
{
	[CompilerGenerated]
	private uint <FileSizeBytes>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <MD5Hash>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Utf8String <Filename>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<DateTimeOffset> <LastModifiedTime>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private uint <UnencryptedDataSizeBytes>k__BackingField; //Field offset: 0x30

	public Utf8String Filename
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public uint FileSizeBytes
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
		[CompilerGenerated]
		 set { } //Length: 3
	}

	public Nullable<DateTimeOffset> LastModifiedTime
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 21
		[CompilerGenerated]
		 set { } //Length: 18
	}

	public Utf8String MD5Hash
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public uint UnencryptedDataSizeBytes
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_Filename() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_FileSizeBytes() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<DateTimeOffset> get_LastModifiedTime() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_MD5Hash() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_UnencryptedDataSizeBytes() { }

	[CompilerGenerated]
	public void set_Filename(Utf8String value) { }

	[CompilerGenerated]
	public void set_FileSizeBytes(uint value) { }

	[CompilerGenerated]
	public void set_LastModifiedTime(Nullable<DateTimeOffset> value) { }

	[CompilerGenerated]
	public void set_MD5Hash(Utf8String value) { }

	[CompilerGenerated]
	public void set_UnencryptedDataSizeBytes(uint value) { }

}

