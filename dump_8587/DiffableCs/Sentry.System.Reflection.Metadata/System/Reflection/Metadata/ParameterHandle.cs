namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct ParameterHandle : IEquatable<ParameterHandle>
{
	private const uint tokenType = 134217728; //Field offset: 0x0
	private const byte tokenTypeSmall = 8; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	private ParameterHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(ParameterHandle other) { }

	internal static ParameterHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(ParameterHandle left, ParameterHandle right) { }

	public static ParameterHandle op_Explicit(Handle handle) { }

	public static ParameterHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(ParameterHandle handle) { }

	public static EntityHandle op_Implicit(ParameterHandle handle) { }

	public static bool op_Inequality(ParameterHandle left, ParameterHandle right) { }

}

