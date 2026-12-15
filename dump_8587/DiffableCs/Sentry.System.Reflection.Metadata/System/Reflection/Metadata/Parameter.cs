namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct Parameter
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x8

	public ParameterAttributes Attributes
	{
		 get { } //Length: 51
	}

	private ParameterHandle Handle
	{
		private get { } //Length: 10
	}

	public StringHandle Name
	{
		 get { } //Length: 51
	}

	public int SequenceNumber
	{
		 get { } //Length: 55
	}

	[NullableContext(1)]
	internal Parameter(MetadataReader reader, ParameterHandle handle) { }

	public ParameterAttributes get_Attributes() { }

	private ParameterHandle get_Handle() { }

	public StringHandle get_Name() { }

	public int get_SequenceNumber() { }

	public CustomAttributeHandleCollection GetCustomAttributes() { }

	public ConstantHandle GetDefaultValue() { }

	public BlobHandle GetMarshallingDescriptor() { }

}

