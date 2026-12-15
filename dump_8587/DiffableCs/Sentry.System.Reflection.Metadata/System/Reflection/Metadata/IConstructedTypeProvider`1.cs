namespace System.Reflection.Metadata;

[NullableContext(1)]
internal interface IConstructedTypeProvider : ISZArrayTypeProvider<TType>
{

	public TType GetArrayType(TType elementType, ArrayShape shape) { }

	public TType GetByReferenceType(TType elementType) { }

	public TType GetGenericInstantiation(TType genericType, ImmutableArray<TType> typeArguments) { }

	public TType GetPointerType(TType elementType) { }

}

