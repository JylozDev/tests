namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct MethodDefinitionHandle : IEquatable<MethodDefinitionHandle>
{
	private const uint tokenType = 100663296; //Field offset: 0x0
	private const byte tokenTypeSmall = 6; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	private MethodDefinitionHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(MethodDefinitionHandle other) { }

	internal static MethodDefinitionHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(MethodDefinitionHandle left, MethodDefinitionHandle right) { }

	public static MethodDefinitionHandle op_Explicit(Handle handle) { }

	public static MethodDefinitionHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(MethodDefinitionHandle handle) { }

	public static EntityHandle op_Implicit(MethodDefinitionHandle handle) { }

	public static bool op_Inequality(MethodDefinitionHandle left, MethodDefinitionHandle right) { }

	public MethodDebugInformationHandle ToDebugInformationHandle() { }

}

