namespace System.Reflection.Metadata;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct PropertyDefinition
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x8

	public PropertyAttributes Attributes
	{
		 get { } //Length: 51
	}

	private PropertyDefinitionHandle Handle
	{
		private get { } //Length: 10
	}

	public StringHandle Name
	{
		 get { } //Length: 51
	}

	public BlobHandle Signature
	{
		 get { } //Length: 51
	}

	internal PropertyDefinition(MetadataReader reader, PropertyDefinitionHandle handle) { }

	public MethodSignature<TType> DecodeSignature(ISignatureTypeProvider<TType, TGenericContext> provider, TGenericContext genericContext) { }

	public PropertyAttributes get_Attributes() { }

	private PropertyDefinitionHandle get_Handle() { }

	public StringHandle get_Name() { }

	public BlobHandle get_Signature() { }

	public PropertyAccessors GetAccessors() { }

	public CustomAttributeHandleCollection GetCustomAttributes() { }

	public ConstantHandle GetDefaultValue() { }

}

