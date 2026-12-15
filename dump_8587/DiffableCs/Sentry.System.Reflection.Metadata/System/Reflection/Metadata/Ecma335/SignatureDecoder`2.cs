namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct SignatureDecoder
{
	private readonly ISignatureTypeProvider<TType, TGenericContext> _provider; //Field offset: 0x0
	private readonly MetadataReader _metadataReaderOpt; //Field offset: 0x0
	private readonly TGenericContext _genericContext; //Field offset: 0x0

	public SignatureDecoder`2(ISignatureTypeProvider<TType, TGenericContext> provider, MetadataReader metadataReader, TGenericContext genericContext) { }

	private void CheckHeader(SignatureHeader header, SignatureKind expectedKind) { }

	private void CheckMethodOrPropertyHeader(SignatureHeader header) { }

	private TType DecodeArrayType(ref BlobReader blobReader) { }

	public TType DecodeFieldSignature(ref BlobReader blobReader) { }

	private TType DecodeGenericTypeInstance(ref BlobReader blobReader) { }

	public ImmutableArray<TType> DecodeLocalSignature(ref BlobReader blobReader) { }

	public MethodSignature<TType> DecodeMethodSignature(ref BlobReader blobReader) { }

	public ImmutableArray<TType> DecodeMethodSpecificationSignature(ref BlobReader blobReader) { }

	private TType DecodeModifiedType(ref BlobReader blobReader, bool isRequired) { }

	public TType DecodeType(ref BlobReader blobReader, bool allowTypeSpecifications = false) { }

	private TType DecodeType(ref BlobReader blobReader, bool allowTypeSpecifications, int typeCode) { }

	private TType DecodeTypeHandle(ref BlobReader blobReader, byte rawTypeKind, bool allowTypeSpecifications) { }

	private ImmutableArray<TType> DecodeTypeSequence(ref BlobReader blobReader) { }

}

