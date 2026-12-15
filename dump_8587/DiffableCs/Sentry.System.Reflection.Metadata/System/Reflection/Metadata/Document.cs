namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct Document
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x8

	private DocumentHandle Handle
	{
		private get { } //Length: 4
	}

	public BlobHandle Hash
	{
		 get { } //Length: 42
	}

	public GuidHandle HashAlgorithm
	{
		 get { } //Length: 42
	}

	public GuidHandle Language
	{
		 get { } //Length: 42
	}

	public DocumentNameBlobHandle Name
	{
		 get { } //Length: 42
	}

	[NullableContext(1)]
	internal Document(MetadataReader reader, DocumentHandle handle) { }

	private DocumentHandle get_Handle() { }

	public BlobHandle get_Hash() { }

	public GuidHandle get_HashAlgorithm() { }

	public GuidHandle get_Language() { }

	public DocumentNameBlobHandle get_Name() { }

}

