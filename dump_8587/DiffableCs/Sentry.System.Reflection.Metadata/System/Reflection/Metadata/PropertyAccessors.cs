namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct PropertyAccessors
{
	private readonly int _getterRowId; //Field offset: 0x0
	private readonly int _setterRowId; //Field offset: 0x4
	private readonly ImmutableArray<MethodDefinitionHandle> _others; //Field offset: 0x8

	public MethodDefinitionHandle Getter
	{
		 get { } //Length: 3
	}

	public ImmutableArray<MethodDefinitionHandle> Others
	{
		 get { } //Length: 5
	}

	public MethodDefinitionHandle Setter
	{
		 get { } //Length: 4
	}

	internal PropertyAccessors(int getterRowId, int setterRowId, ImmutableArray<MethodDefinitionHandle> others) { }

	public MethodDefinitionHandle get_Getter() { }

	public ImmutableArray<MethodDefinitionHandle> get_Others() { }

	public MethodDefinitionHandle get_Setter() { }

}

