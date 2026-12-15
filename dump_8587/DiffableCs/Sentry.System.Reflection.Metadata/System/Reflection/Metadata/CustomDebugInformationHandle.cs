namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct CustomDebugInformationHandle : IEquatable<CustomDebugInformationHandle>
{
	private const uint tokenType = 922746880; //Field offset: 0x0
	private const byte tokenTypeSmall = 55; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	private CustomDebugInformationHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(CustomDebugInformationHandle other) { }

	internal static CustomDebugInformationHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(CustomDebugInformationHandle left, CustomDebugInformationHandle right) { }

	public static CustomDebugInformationHandle op_Explicit(Handle handle) { }

	public static CustomDebugInformationHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(CustomDebugInformationHandle handle) { }

	public static EntityHandle op_Implicit(CustomDebugInformationHandle handle) { }

	public static bool op_Inequality(CustomDebugInformationHandle left, CustomDebugInformationHandle right) { }

}

