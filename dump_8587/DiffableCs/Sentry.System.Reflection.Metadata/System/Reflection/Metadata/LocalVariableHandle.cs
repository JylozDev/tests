namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct LocalVariableHandle : IEquatable<LocalVariableHandle>
{
	private const uint tokenType = 855638016; //Field offset: 0x0
	private const byte tokenTypeSmall = 51; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	private LocalVariableHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(LocalVariableHandle other) { }

	internal static LocalVariableHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(LocalVariableHandle left, LocalVariableHandle right) { }

	public static LocalVariableHandle op_Explicit(Handle handle) { }

	public static LocalVariableHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(LocalVariableHandle handle) { }

	public static EntityHandle op_Implicit(LocalVariableHandle handle) { }

	public static bool op_Inequality(LocalVariableHandle left, LocalVariableHandle right) { }

}

