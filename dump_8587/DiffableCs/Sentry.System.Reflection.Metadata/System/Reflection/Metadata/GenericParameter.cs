namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct GenericParameter
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x8

	public GenericParameterAttributes Attributes
	{
		 get { } //Length: 42
	}

	private GenericParameterHandle Handle
	{
		private get { } //Length: 4
	}

	public int Index
	{
		 get { } //Length: 46
	}

	public StringHandle Name
	{
		 get { } //Length: 42
	}

	public EntityHandle Parent
	{
		 get { } //Length: 42
	}

	[NullableContext(1)]
	internal GenericParameter(MetadataReader reader, GenericParameterHandle handle) { }

	public GenericParameterAttributes get_Attributes() { }

	private GenericParameterHandle get_Handle() { }

	public int get_Index() { }

	public StringHandle get_Name() { }

	public EntityHandle get_Parent() { }

	public GenericParameterConstraintHandleCollection GetConstraints() { }

	public CustomAttributeHandleCollection GetCustomAttributes() { }

}

