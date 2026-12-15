namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct ModuleDefinitionHandle : IEquatable<ModuleDefinitionHandle>
{
	private const uint tokenType = 0; //Field offset: 0x0
	private const byte tokenTypeSmall = 0; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	internal ModuleDefinitionHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(ModuleDefinitionHandle other) { }

	internal static ModuleDefinitionHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(ModuleDefinitionHandle left, ModuleDefinitionHandle right) { }

	public static ModuleDefinitionHandle op_Explicit(Handle handle) { }

	public static ModuleDefinitionHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(ModuleDefinitionHandle handle) { }

	public static EntityHandle op_Implicit(ModuleDefinitionHandle handle) { }

	public static bool op_Inequality(ModuleDefinitionHandle left, ModuleDefinitionHandle right) { }

}

