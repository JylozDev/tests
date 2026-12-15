namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct EventAccessors
{
	private readonly int _adderRowId; //Field offset: 0x0
	private readonly int _removerRowId; //Field offset: 0x4
	private readonly int _raiserRowId; //Field offset: 0x8
	private readonly ImmutableArray<MethodDefinitionHandle> _others; //Field offset: 0x10

	public MethodDefinitionHandle Adder
	{
		 get { } //Length: 3
	}

	public ImmutableArray<MethodDefinitionHandle> Others
	{
		 get { } //Length: 5
	}

	public MethodDefinitionHandle Raiser
	{
		 get { } //Length: 4
	}

	public MethodDefinitionHandle Remover
	{
		 get { } //Length: 4
	}

	internal EventAccessors(int adderRowId, int removerRowId, int raiserRowId, ImmutableArray<MethodDefinitionHandle> others) { }

	public MethodDefinitionHandle get_Adder() { }

	public ImmutableArray<MethodDefinitionHandle> get_Others() { }

	public MethodDefinitionHandle get_Raiser() { }

	public MethodDefinitionHandle get_Remover() { }

}

