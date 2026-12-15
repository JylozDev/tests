namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct LocalConstant
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x8

	private LocalConstantHandle Handle
	{
		private get { } //Length: 4
	}

	public StringHandle Name
	{
		 get { } //Length: 42
	}

	public BlobHandle Signature
	{
		 get { } //Length: 42
	}

	[NullableContext(1)]
	internal LocalConstant(MetadataReader reader, LocalConstantHandle handle) { }

	private LocalConstantHandle get_Handle() { }

	public StringHandle get_Name() { }

	public BlobHandle get_Signature() { }

}

