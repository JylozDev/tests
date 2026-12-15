namespace System.Reflection.Metadata;

[NullableContext(1)]
internal interface ICustomAttributeTypeProvider : ISimpleTypeProvider<TType>, ISZArrayTypeProvider<TType>
{

	public TType GetSystemType() { }

	public TType GetTypeFromSerializedName(string name) { }

	public PrimitiveTypeCode GetUnderlyingEnumType(TType type) { }

	public bool IsSystemType(TType type) { }

}

