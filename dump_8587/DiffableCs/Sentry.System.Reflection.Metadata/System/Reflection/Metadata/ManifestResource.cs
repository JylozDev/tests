namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct ManifestResource
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x8

	public ManifestResourceAttributes Attributes
	{
		 get { } //Length: 42
	}

	private ManifestResourceHandle Handle
	{
		private get { } //Length: 4
	}

	public EntityHandle Implementation
	{
		 get { } //Length: 42
	}

	public StringHandle Name
	{
		 get { } //Length: 42
	}

	public long Offset
	{
		 get { } //Length: 45
	}

	[NullableContext(1)]
	internal ManifestResource(MetadataReader reader, ManifestResourceHandle handle) { }

	public ManifestResourceAttributes get_Attributes() { }

	private ManifestResourceHandle get_Handle() { }

	public EntityHandle get_Implementation() { }

	public StringHandle get_Name() { }

	public long get_Offset() { }

	public CustomAttributeHandleCollection GetCustomAttributes() { }

}

