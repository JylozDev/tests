namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct LocalScope
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x8

	public int EndOffset
	{
		 get { } //Length: 42
	}

	private LocalScopeHandle Handle
	{
		private get { } //Length: 4
	}

	public ImportScopeHandle ImportScope
	{
		 get { } //Length: 42
	}

	public int Length
	{
		 get { } //Length: 42
	}

	public MethodDefinitionHandle Method
	{
		 get { } //Length: 42
	}

	public int StartOffset
	{
		 get { } //Length: 42
	}

	[NullableContext(1)]
	internal LocalScope(MetadataReader reader, LocalScopeHandle handle) { }

	public int get_EndOffset() { }

	private LocalScopeHandle get_Handle() { }

	public ImportScopeHandle get_ImportScope() { }

	public int get_Length() { }

	public MethodDefinitionHandle get_Method() { }

	public int get_StartOffset() { }

	public ChildrenEnumerator GetChildren() { }

	public LocalConstantHandleCollection GetLocalConstants() { }

	public LocalVariableHandleCollection GetLocalVariables() { }

}

