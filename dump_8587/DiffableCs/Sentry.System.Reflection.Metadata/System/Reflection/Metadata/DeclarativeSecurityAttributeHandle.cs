namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct DeclarativeSecurityAttributeHandle : IEquatable<DeclarativeSecurityAttributeHandle>
{
	private const uint tokenType = 234881024; //Field offset: 0x0
	private const byte tokenTypeSmall = 14; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	private DeclarativeSecurityAttributeHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(DeclarativeSecurityAttributeHandle other) { }

	internal static DeclarativeSecurityAttributeHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(DeclarativeSecurityAttributeHandle left, DeclarativeSecurityAttributeHandle right) { }

	public static DeclarativeSecurityAttributeHandle op_Explicit(Handle handle) { }

	public static DeclarativeSecurityAttributeHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(DeclarativeSecurityAttributeHandle handle) { }

	public static EntityHandle op_Implicit(DeclarativeSecurityAttributeHandle handle) { }

	public static bool op_Inequality(DeclarativeSecurityAttributeHandle left, DeclarativeSecurityAttributeHandle right) { }

}

