namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct GenericParameterConstraint
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x8

	private GenericParameterConstraintHandle Handle
	{
		private get { } //Length: 4
	}

	public GenericParameterHandle Parameter
	{
		 get { } //Length: 42
	}

	public EntityHandle Type
	{
		 get { } //Length: 42
	}

	[NullableContext(1)]
	internal GenericParameterConstraint(MetadataReader reader, GenericParameterConstraintHandle handle) { }

	private GenericParameterConstraintHandle get_Handle() { }

	public GenericParameterHandle get_Parameter() { }

	public EntityHandle get_Type() { }

	public CustomAttributeHandleCollection GetCustomAttributes() { }

}

