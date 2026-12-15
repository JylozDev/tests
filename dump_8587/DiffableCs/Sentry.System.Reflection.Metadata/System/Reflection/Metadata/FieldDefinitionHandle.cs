namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct FieldDefinitionHandle : IEquatable<FieldDefinitionHandle>
{
	private const uint tokenType = 67108864; //Field offset: 0x0
	private const byte tokenTypeSmall = 4; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	private FieldDefinitionHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(FieldDefinitionHandle other) { }

	internal static FieldDefinitionHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(FieldDefinitionHandle left, FieldDefinitionHandle right) { }

	public static FieldDefinitionHandle op_Explicit(Handle handle) { }

	public static FieldDefinitionHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(FieldDefinitionHandle handle) { }

	public static EntityHandle op_Implicit(FieldDefinitionHandle handle) { }

	public static bool op_Inequality(FieldDefinitionHandle left, FieldDefinitionHandle right) { }

}

