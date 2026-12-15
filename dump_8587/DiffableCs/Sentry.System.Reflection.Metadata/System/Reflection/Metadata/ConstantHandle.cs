namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct ConstantHandle : IEquatable<ConstantHandle>
{
	private const uint tokenType = 184549376; //Field offset: 0x0
	private const byte tokenTypeSmall = 11; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	private ConstantHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(ConstantHandle other) { }

	internal static ConstantHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(ConstantHandle left, ConstantHandle right) { }

	public static ConstantHandle op_Explicit(Handle handle) { }

	public static ConstantHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(ConstantHandle handle) { }

	public static EntityHandle op_Implicit(ConstantHandle handle) { }

	public static bool op_Inequality(ConstantHandle left, ConstantHandle right) { }

}

