namespace System.Reflection.Metadata.Ecma335;

internal sealed class NamespaceData
{
	public readonly StringHandle Name; //Field offset: 0x10
	[Nullable(1)]
	public readonly string FullName; //Field offset: 0x18
	public readonly NamespaceDefinitionHandle Parent; //Field offset: 0x20
	public readonly ImmutableArray<NamespaceDefinitionHandle> NamespaceDefinitions; //Field offset: 0x28
	public readonly ImmutableArray<TypeDefinitionHandle> TypeDefinitions; //Field offset: 0x30
	public readonly ImmutableArray<ExportedTypeHandle> ExportedTypes; //Field offset: 0x38

	public NamespaceData(StringHandle name, string fullName, NamespaceDefinitionHandle parent, ImmutableArray<NamespaceDefinitionHandle> namespaceDefinitions, ImmutableArray<TypeDefinitionHandle> typeDefinitions, ImmutableArray<ExportedTypeHandle> exportedTypes) { }

}

