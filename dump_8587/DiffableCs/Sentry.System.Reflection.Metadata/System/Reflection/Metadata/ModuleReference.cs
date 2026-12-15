namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct ModuleReference
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x8

	private ModuleReferenceHandle Handle
	{
		private get { } //Length: 10
	}

	public StringHandle Name
	{
		 get { } //Length: 51
	}

	[NullableContext(1)]
	internal ModuleReference(MetadataReader reader, ModuleReferenceHandle handle) { }

	private ModuleReferenceHandle get_Handle() { }

	public StringHandle get_Name() { }

	public CustomAttributeHandleCollection GetCustomAttributes() { }

}

