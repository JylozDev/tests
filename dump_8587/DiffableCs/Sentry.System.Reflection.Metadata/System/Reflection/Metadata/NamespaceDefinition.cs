namespace System.Reflection.Metadata;

internal struct NamespaceDefinition
{
	private readonly NamespaceData _data; //Field offset: 0x0

	public ImmutableArray<ExportedTypeHandle> ExportedTypes
	{
		 get { } //Length: 26
	}

	public StringHandle Name
	{
		 get { } //Length: 25
	}

	public ImmutableArray<NamespaceDefinitionHandle> NamespaceDefinitions
	{
		 get { } //Length: 26
	}

	public NamespaceDefinitionHandle Parent
	{
		 get { } //Length: 25
	}

	public ImmutableArray<TypeDefinitionHandle> TypeDefinitions
	{
		 get { } //Length: 26
	}

	[NullableContext(1)]
	internal NamespaceDefinition(NamespaceData data) { }

	public ImmutableArray<ExportedTypeHandle> get_ExportedTypes() { }

	public StringHandle get_Name() { }

	public ImmutableArray<NamespaceDefinitionHandle> get_NamespaceDefinitions() { }

	public NamespaceDefinitionHandle get_Parent() { }

	public ImmutableArray<TypeDefinitionHandle> get_TypeDefinitions() { }

}

