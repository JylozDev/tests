namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct ReservedBlob
{
	[CompilerGenerated]
	private readonly THandle <Handle>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Blob <Content>k__BackingField; //Field offset: 0x0

	public Blob Content
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public THandle Handle
	{
		[CompilerGenerated]
		 get { } //Length: 3
	}

	internal ReservedBlob`1(THandle handle, Blob content) { }

	public BlobWriter CreateWriter() { }

	[CompilerGenerated]
	public Blob get_Content() { }

	[CompilerGenerated]
	public THandle get_Handle() { }

}

