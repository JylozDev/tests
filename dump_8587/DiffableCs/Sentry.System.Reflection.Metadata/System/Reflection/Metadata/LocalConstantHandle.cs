namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct LocalConstantHandle : IEquatable<LocalConstantHandle>
{
	private const uint tokenType = 872415232; //Field offset: 0x0
	private const byte tokenTypeSmall = 52; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	private LocalConstantHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(LocalConstantHandle other) { }

	internal static LocalConstantHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(LocalConstantHandle left, LocalConstantHandle right) { }

	public static LocalConstantHandle op_Explicit(Handle handle) { }

	public static LocalConstantHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(LocalConstantHandle handle) { }

	public static EntityHandle op_Implicit(LocalConstantHandle handle) { }

	public static bool op_Inequality(LocalConstantHandle left, LocalConstantHandle right) { }

}

