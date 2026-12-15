namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct AssemblyDefinitionHandle : IEquatable<AssemblyDefinitionHandle>
{
	private const uint tokenType = 536870912; //Field offset: 0x0
	private const byte tokenTypeSmall = 32; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	internal AssemblyDefinitionHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(AssemblyDefinitionHandle other) { }

	internal static AssemblyDefinitionHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(AssemblyDefinitionHandle left, AssemblyDefinitionHandle right) { }

	public static AssemblyDefinitionHandle op_Explicit(Handle handle) { }

	public static AssemblyDefinitionHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(AssemblyDefinitionHandle handle) { }

	public static EntityHandle op_Implicit(AssemblyDefinitionHandle handle) { }

	public static bool op_Inequality(AssemblyDefinitionHandle left, AssemblyDefinitionHandle right) { }

}

