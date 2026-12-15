namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct CustomAttributeDecoder
{
	private struct ArgumentTypeInfo
	{
		public TType Type; //Field offset: 0x0
		public TType ElementType; //Field offset: 0x0
		public SerializationTypeCode TypeCode; //Field offset: 0x0
		public SerializationTypeCode ElementTypeCode; //Field offset: 0x0

	}

	private readonly ICustomAttributeTypeProvider<TType> _provider; //Field offset: 0x0
	private readonly MetadataReader _reader; //Field offset: 0x0

	[NullableContext(1)]
	public CustomAttributeDecoder`1(ICustomAttributeTypeProvider<TType> provider, MetadataReader reader) { }

	private CustomAttributeTypedArgument<TType> DecodeArgument(ref BlobReader valueReader, ArgumentTypeInfo<TType> info) { }

	private Nullable<ImmutableArray`1<CustomAttributeTypedArgument`1<TType>>> DecodeArrayArgument(ref BlobReader blobReader, ArgumentTypeInfo<TType> info) { }

	private ImmutableArray<CustomAttributeTypedArgument`1<TType>> DecodeFixedArguments(ref BlobReader signatureReader, ref BlobReader valueReader, int count) { }

	private ArgumentTypeInfo<TType> DecodeFixedArgumentType(ref BlobReader signatureReader, bool isElementType = false) { }

	private ImmutableArray<CustomAttributeNamedArgument`1<TType>> DecodeNamedArguments(ref BlobReader valueReader) { }

	private ArgumentTypeInfo<TType> DecodeNamedArgumentType(ref BlobReader valueReader, bool isElementType = false) { }

	public CustomAttributeValue<TType> DecodeValue(EntityHandle constructor, BlobHandle value) { }

	private TType GetTypeFromHandle(EntityHandle handle) { }

}

