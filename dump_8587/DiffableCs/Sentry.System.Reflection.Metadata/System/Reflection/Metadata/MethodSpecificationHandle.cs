namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct MethodSpecificationHandle : IEquatable<MethodSpecificationHandle>
{
	private const uint tokenType = 721420288; //Field offset: 0x0
	private const byte tokenTypeSmall = 43; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	private MethodSpecificationHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(MethodSpecificationHandle other) { }

	internal static MethodSpecificationHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(MethodSpecificationHandle left, MethodSpecificationHandle right) { }

	public static MethodSpecificationHandle op_Explicit(Handle handle) { }

	public static MethodSpecificationHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(MethodSpecificationHandle handle) { }

	public static EntityHandle op_Implicit(MethodSpecificationHandle handle) { }

	public static bool op_Inequality(MethodSpecificationHandle left, MethodSpecificationHandle right) { }

}

