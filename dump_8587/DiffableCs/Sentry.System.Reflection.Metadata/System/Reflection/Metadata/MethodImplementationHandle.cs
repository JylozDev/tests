namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct MethodImplementationHandle : IEquatable<MethodImplementationHandle>
{
	private const uint tokenType = 419430400; //Field offset: 0x0
	private const byte tokenTypeSmall = 25; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	private MethodImplementationHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(MethodImplementationHandle other) { }

	internal static MethodImplementationHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(MethodImplementationHandle left, MethodImplementationHandle right) { }

	public static MethodImplementationHandle op_Explicit(Handle handle) { }

	public static MethodImplementationHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(MethodImplementationHandle handle) { }

	public static EntityHandle op_Implicit(MethodImplementationHandle handle) { }

	public static bool op_Inequality(MethodImplementationHandle left, MethodImplementationHandle right) { }

}

