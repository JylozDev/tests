namespace System.Reflection.Metadata;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct StandaloneSignature
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x8

	private StandaloneSignatureHandle Handle
	{
		private get { } //Length: 10
	}

	public BlobHandle Signature
	{
		 get { } //Length: 42
	}

	internal StandaloneSignature(MetadataReader reader, StandaloneSignatureHandle handle) { }

	public ImmutableArray<TType> DecodeLocalSignature(ISignatureTypeProvider<TType, TGenericContext> provider, TGenericContext genericContext) { }

	public MethodSignature<TType> DecodeMethodSignature(ISignatureTypeProvider<TType, TGenericContext> provider, TGenericContext genericContext) { }

	private StandaloneSignatureHandle get_Handle() { }

	public BlobHandle get_Signature() { }

	public CustomAttributeHandleCollection GetCustomAttributes() { }

	public StandaloneSignatureKind GetKind() { }

}

