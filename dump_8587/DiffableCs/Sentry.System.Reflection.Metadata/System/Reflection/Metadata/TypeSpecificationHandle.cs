namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct TypeSpecificationHandle : IEquatable<TypeSpecificationHandle>
{
	private const uint tokenType = 452984832; //Field offset: 0x0
	private const byte tokenTypeSmall = 27; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	private TypeSpecificationHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(TypeSpecificationHandle other) { }

	internal static TypeSpecificationHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(TypeSpecificationHandle left, TypeSpecificationHandle right) { }

	public static TypeSpecificationHandle op_Explicit(Handle handle) { }

	public static TypeSpecificationHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(TypeSpecificationHandle handle) { }

	public static EntityHandle op_Implicit(TypeSpecificationHandle handle) { }

	public static bool op_Inequality(TypeSpecificationHandle left, TypeSpecificationHandle right) { }

}

