namespace System.Reflection.Metadata;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct MethodSpecification
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x8

	private MethodSpecificationHandle Handle
	{
		private get { } //Length: 10
	}

	public EntityHandle Method
	{
		 get { } //Length: 51
	}

	public BlobHandle Signature
	{
		 get { } //Length: 51
	}

	internal MethodSpecification(MetadataReader reader, MethodSpecificationHandle handle) { }

	public ImmutableArray<TType> DecodeSignature(ISignatureTypeProvider<TType, TGenericContext> provider, TGenericContext genericContext) { }

	private MethodSpecificationHandle get_Handle() { }

	public EntityHandle get_Method() { }

	public BlobHandle get_Signature() { }

	public CustomAttributeHandleCollection GetCustomAttributes() { }

}

