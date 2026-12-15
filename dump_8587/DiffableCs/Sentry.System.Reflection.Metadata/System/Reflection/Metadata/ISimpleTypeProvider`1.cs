namespace System.Reflection.Metadata;

[NullableContext(1)]
internal interface ISimpleTypeProvider
{

	public TType GetPrimitiveType(PrimitiveTypeCode typeCode) { }

	public TType GetTypeFromDefinition(MetadataReader reader, TypeDefinitionHandle handle, byte rawTypeKind) { }

	public TType GetTypeFromReference(MetadataReader reader, TypeReferenceHandle handle, byte rawTypeKind) { }

}

