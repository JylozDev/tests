namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct PropertyDefinitionHandle : IEquatable<PropertyDefinitionHandle>
{
	private const uint tokenType = 385875968; //Field offset: 0x0
	private const byte tokenTypeSmall = 23; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	private PropertyDefinitionHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(PropertyDefinitionHandle other) { }

	internal static PropertyDefinitionHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(PropertyDefinitionHandle left, PropertyDefinitionHandle right) { }

	public static PropertyDefinitionHandle op_Explicit(Handle handle) { }

	public static PropertyDefinitionHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(PropertyDefinitionHandle handle) { }

	public static EntityHandle op_Implicit(PropertyDefinitionHandle handle) { }

	public static bool op_Inequality(PropertyDefinitionHandle left, PropertyDefinitionHandle right) { }

}

