namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct Constant
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x8

	private ConstantHandle Handle
	{
		private get { } //Length: 4
	}

	public EntityHandle Parent
	{
		 get { } //Length: 42
	}

	public ConstantTypeCode TypeCode
	{
		 get { } //Length: 42
	}

	public BlobHandle Value
	{
		 get { } //Length: 42
	}

	[NullableContext(1)]
	internal Constant(MetadataReader reader, int rowId) { }

	private ConstantHandle get_Handle() { }

	public EntityHandle get_Parent() { }

	public ConstantTypeCode get_TypeCode() { }

	public BlobHandle get_Value() { }

}

