namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct EventDefinition
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x8

	public EventAttributes Attributes
	{
		 get { } //Length: 42
	}

	private EventDefinitionHandle Handle
	{
		private get { } //Length: 4
	}

	public StringHandle Name
	{
		 get { } //Length: 42
	}

	public EntityHandle Type
	{
		 get { } //Length: 42
	}

	[NullableContext(1)]
	internal EventDefinition(MetadataReader reader, EventDefinitionHandle handle) { }

	public EventAttributes get_Attributes() { }

	private EventDefinitionHandle get_Handle() { }

	public StringHandle get_Name() { }

	public EntityHandle get_Type() { }

	public EventAccessors GetAccessors() { }

	public CustomAttributeHandleCollection GetCustomAttributes() { }

}

