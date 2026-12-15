namespace System.Reflection.Metadata;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct TypeSpecification
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x8

	private TypeSpecificationHandle Handle
	{
		private get { } //Length: 10
	}

	public BlobHandle Signature
	{
		 get { } //Length: 524
	}

	internal TypeSpecification(MetadataReader reader, TypeSpecificationHandle handle) { }

	public TType DecodeSignature(ISignatureTypeProvider<TType, TGenericContext> provider, TGenericContext genericContext) { }

	private TypeSpecificationHandle get_Handle() { }

	public BlobHandle get_Signature() { }

	public CustomAttributeHandleCollection GetCustomAttributes() { }

}

