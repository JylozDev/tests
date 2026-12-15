namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct AssemblyFile
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x8

	public bool ContainsMetadata
	{
		 get { } //Length: 48
	}

	private AssemblyFileHandle Handle
	{
		private get { } //Length: 4
	}

	public BlobHandle HashValue
	{
		 get { } //Length: 42
	}

	public StringHandle Name
	{
		 get { } //Length: 42
	}

	[NullableContext(1)]
	internal AssemblyFile(MetadataReader reader, AssemblyFileHandle handle) { }

	public bool get_ContainsMetadata() { }

	private AssemblyFileHandle get_Handle() { }

	public BlobHandle get_HashValue() { }

	public StringHandle get_Name() { }

	public CustomAttributeHandleCollection GetCustomAttributes() { }

}

