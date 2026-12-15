namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct LocalVariable
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x8

	public LocalVariableAttributes Attributes
	{
		 get { } //Length: 42
	}

	private LocalVariableHandle Handle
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

	[NullableContext(1)]
	internal LocalVariable(MetadataReader reader, LocalVariableHandle handle) { }

	public LocalVariableAttributes get_Attributes() { }

	private LocalVariableHandle get_Handle() { }

	public int get_Index() { }

	public StringHandle get_Name() { }

}

