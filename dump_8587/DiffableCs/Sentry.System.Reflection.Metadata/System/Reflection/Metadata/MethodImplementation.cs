namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct MethodImplementation
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x8

	private MethodImplementationHandle Handle
	{
		private get { } //Length: 10
	}

	public EntityHandle MethodBody
	{
		 get { } //Length: 51
	}

	public EntityHandle MethodDeclaration
	{
		 get { } //Length: 51
	}

	public TypeDefinitionHandle Type
	{
		 get { } //Length: 51
	}

	[NullableContext(1)]
	internal MethodImplementation(MetadataReader reader, MethodImplementationHandle handle) { }

	private MethodImplementationHandle get_Handle() { }

	public EntityHandle get_MethodBody() { }

	public EntityHandle get_MethodDeclaration() { }

	public TypeDefinitionHandle get_Type() { }

	public CustomAttributeHandleCollection GetCustomAttributes() { }

}

