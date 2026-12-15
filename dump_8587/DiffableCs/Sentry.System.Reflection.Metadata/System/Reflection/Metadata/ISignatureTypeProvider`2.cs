namespace System.Reflection.Metadata;

[NullableContext(1)]
internal interface ISignatureTypeProvider : ISimpleTypeProvider<TType>, IConstructedTypeProvider<TType>, ISZArrayTypeProvider<TType>
{

	public TType GetFunctionPointerType(MethodSignature<TType> signature) { }

	public TType GetGenericMethodParameter(TGenericContext genericContext, int index) { }

	public TType GetGenericTypeParameter(TGenericContext genericContext, int index) { }

	public TType GetModifiedType(TType modifier, TType unmodifiedType, bool isRequired) { }

	public TType GetPinnedType(TType elementType) { }

	public TType GetTypeFromSpecification(MetadataReader reader, TGenericContext genericContext, TypeSpecificationHandle handle, byte rawTypeKind) { }

}

