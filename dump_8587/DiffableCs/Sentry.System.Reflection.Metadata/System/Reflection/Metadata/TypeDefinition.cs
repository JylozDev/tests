namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct TypeDefinition
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly uint _treatmentAndRowId; //Field offset: 0x8

	public TypeAttributes Attributes
	{
		 get { } //Length: 81
	}

	public EntityHandle BaseType
	{
		 get { } //Length: 60
	}

	private TypeDefinitionHandle Handle
	{
		private get { } //Length: 16
	}

	public bool IsNested
	{
		 get { } //Length: 93
	}

	public StringHandle Name
	{
		 get { } //Length: 81
	}

	public StringHandle Namespace
	{
		 get { } //Length: 60
	}

	public NamespaceDefinitionHandle NamespaceDefinition
	{
		 get { } //Length: 60
	}

	private int RowId
	{
		private get { } //Length: 9
	}

	private TypeDefTreatment Treatment
	{
		private get { } //Length: 5
	}

	[NullableContext(1)]
	internal TypeDefinition(MetadataReader reader, uint treatmentAndRowId) { }

	public TypeAttributes get_Attributes() { }

	public EntityHandle get_BaseType() { }

	private TypeDefinitionHandle get_Handle() { }

	public bool get_IsNested() { }

	public StringHandle get_Name() { }

	public StringHandle get_Namespace() { }

	public NamespaceDefinitionHandle get_NamespaceDefinition() { }

	private int get_RowId() { }

	private TypeDefTreatment get_Treatment() { }

	public CustomAttributeHandleCollection GetCustomAttributes() { }

	public DeclarativeSecurityAttributeHandleCollection GetDeclarativeSecurityAttributes() { }

	public TypeDefinitionHandle GetDeclaringType() { }

	public EventDefinitionHandleCollection GetEvents() { }

	public FieldDefinitionHandleCollection GetFields() { }

	public GenericParameterHandleCollection GetGenericParameters() { }

	public InterfaceImplementationHandleCollection GetInterfaceImplementations() { }

	public TypeLayout GetLayout() { }

	public MethodImplementationHandleCollection GetMethodImplementations() { }

	public MethodDefinitionHandleCollection GetMethods() { }

	public ImmutableArray<TypeDefinitionHandle> GetNestedTypes() { }

	private EntityHandle GetProjectedBaseType() { }

	private TypeAttributes GetProjectedFlags() { }

	private StringHandle GetProjectedName() { }

	private NamespaceDefinitionHandle GetProjectedNamespace() { }

	private StringHandle GetProjectedNamespaceString() { }

	public PropertyDefinitionHandleCollection GetProperties() { }

}

