namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct ModuleDefinition
{
	private readonly MetadataReader _reader; //Field offset: 0x0

	public GuidHandle BaseGenerationId
	{
		 get { } //Length: 35
	}

	public int Generation
	{
		 get { } //Length: 39
	}

	public GuidHandle GenerationId
	{
		 get { } //Length: 35
	}

	public GuidHandle Mvid
	{
		 get { } //Length: 35
	}

	public StringHandle Name
	{
		 get { } //Length: 35
	}

	[NullableContext(1)]
	internal ModuleDefinition(MetadataReader reader) { }

	public GuidHandle get_BaseGenerationId() { }

	public int get_Generation() { }

	public GuidHandle get_GenerationId() { }

	public GuidHandle get_Mvid() { }

	public StringHandle get_Name() { }

	public CustomAttributeHandleCollection GetCustomAttributes() { }

}

