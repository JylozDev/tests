namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct GenericParameterHandle : IEquatable<GenericParameterHandle>
{
	private const uint tokenType = 704643072; //Field offset: 0x0
	private const byte tokenTypeSmall = 42; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	private GenericParameterHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(GenericParameterHandle other) { }

	internal static GenericParameterHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(GenericParameterHandle left, GenericParameterHandle right) { }

	public static GenericParameterHandle op_Explicit(Handle handle) { }

	public static GenericParameterHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(GenericParameterHandle handle) { }

	public static EntityHandle op_Implicit(GenericParameterHandle handle) { }

	public static bool op_Inequality(GenericParameterHandle left, GenericParameterHandle right) { }

}

