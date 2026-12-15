namespace System.Reflection.Metadata;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct ExportedType
{
	internal readonly MetadataReader reader; //Field offset: 0x0
	internal readonly int rowId; //Field offset: 0x8

	public TypeAttributes Attributes
	{
		 get { } //Length: 42
	}

	private ExportedTypeHandle Handle
	{
		private get { } //Length: 4
	}

	public EntityHandle Implementation
	{
		 get { } //Length: 42
	}

	public bool IsForwarder
	{
		 get { } //Length: 169
	}

	public StringHandle Name
	{
		 get { } //Length: 42
	}

	public StringHandle Namespace
	{
		 get { } //Length: 42
	}

	public NamespaceDefinitionHandle NamespaceDefinition
	{
		 get { } //Length: 42
	}

	internal ExportedType(MetadataReader reader, int rowId) { }

	public TypeAttributes get_Attributes() { }

	private ExportedTypeHandle get_Handle() { }

	public EntityHandle get_Implementation() { }

	public bool get_IsForwarder() { }

	public StringHandle get_Name() { }

	public StringHandle get_Namespace() { }

	public NamespaceDefinitionHandle get_NamespaceDefinition() { }

	public CustomAttributeHandleCollection GetCustomAttributes() { }

}

