namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct TypeDefinitionHandle : IEquatable<TypeDefinitionHandle>
{
	private const uint tokenType = 33554432; //Field offset: 0x0
	private const byte tokenTypeSmall = 2; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	private TypeDefinitionHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(TypeDefinitionHandle other) { }

	internal static TypeDefinitionHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(TypeDefinitionHandle left, TypeDefinitionHandle right) { }

	public static TypeDefinitionHandle op_Explicit(Handle handle) { }

	public static TypeDefinitionHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(TypeDefinitionHandle handle) { }

	public static EntityHandle op_Implicit(TypeDefinitionHandle handle) { }

	public static bool op_Inequality(TypeDefinitionHandle left, TypeDefinitionHandle right) { }

}

