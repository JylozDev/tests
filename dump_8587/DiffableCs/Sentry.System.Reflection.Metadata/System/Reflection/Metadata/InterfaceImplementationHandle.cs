namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct InterfaceImplementationHandle : IEquatable<InterfaceImplementationHandle>
{
	private const uint tokenType = 150994944; //Field offset: 0x0
	private const byte tokenTypeSmall = 9; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	internal InterfaceImplementationHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(InterfaceImplementationHandle other) { }

	internal static InterfaceImplementationHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(InterfaceImplementationHandle left, InterfaceImplementationHandle right) { }

	public static InterfaceImplementationHandle op_Explicit(Handle handle) { }

	public static InterfaceImplementationHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(InterfaceImplementationHandle handle) { }

	public static EntityHandle op_Implicit(InterfaceImplementationHandle handle) { }

	public static bool op_Inequality(InterfaceImplementationHandle left, InterfaceImplementationHandle right) { }

}

