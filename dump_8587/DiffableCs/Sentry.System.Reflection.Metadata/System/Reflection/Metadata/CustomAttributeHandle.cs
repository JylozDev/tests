namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct CustomAttributeHandle : IEquatable<CustomAttributeHandle>
{
	private const uint tokenType = 201326592; //Field offset: 0x0
	private const byte tokenTypeSmall = 12; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	private CustomAttributeHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(CustomAttributeHandle other) { }

	internal static CustomAttributeHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(CustomAttributeHandle left, CustomAttributeHandle right) { }

	public static CustomAttributeHandle op_Explicit(Handle handle) { }

	public static CustomAttributeHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(CustomAttributeHandle handle) { }

	public static EntityHandle op_Implicit(CustomAttributeHandle handle) { }

	public static bool op_Inequality(CustomAttributeHandle left, CustomAttributeHandle right) { }

}

