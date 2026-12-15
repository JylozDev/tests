namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct TypeReferenceHandle : IEquatable<TypeReferenceHandle>
{
	private const uint tokenType = 16777216; //Field offset: 0x0
	private const byte tokenTypeSmall = 1; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	private TypeReferenceHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(TypeReferenceHandle other) { }

	internal static TypeReferenceHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(TypeReferenceHandle left, TypeReferenceHandle right) { }

	public static TypeReferenceHandle op_Explicit(Handle handle) { }

	public static TypeReferenceHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(TypeReferenceHandle handle) { }

	public static EntityHandle op_Implicit(TypeReferenceHandle handle) { }

	public static bool op_Inequality(TypeReferenceHandle left, TypeReferenceHandle right) { }

}

