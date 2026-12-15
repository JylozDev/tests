namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct GenericParameterConstraintHandle : IEquatable<GenericParameterConstraintHandle>
{
	private const uint tokenType = 738197504; //Field offset: 0x0
	private const byte tokenTypeSmall = 44; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	private GenericParameterConstraintHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(GenericParameterConstraintHandle other) { }

	internal static GenericParameterConstraintHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(GenericParameterConstraintHandle left, GenericParameterConstraintHandle right) { }

	public static GenericParameterConstraintHandle op_Explicit(Handle handle) { }

	public static GenericParameterConstraintHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(GenericParameterConstraintHandle handle) { }

	public static EntityHandle op_Implicit(GenericParameterConstraintHandle handle) { }

	public static bool op_Inequality(GenericParameterConstraintHandle left, GenericParameterConstraintHandle right) { }

}

