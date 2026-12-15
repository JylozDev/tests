namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct MethodDebugInformationHandle : IEquatable<MethodDebugInformationHandle>
{
	private const uint tokenType = 822083584; //Field offset: 0x0
	private const byte tokenTypeSmall = 49; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	private MethodDebugInformationHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(MethodDebugInformationHandle other) { }

	internal static MethodDebugInformationHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(MethodDebugInformationHandle left, MethodDebugInformationHandle right) { }

	public static MethodDebugInformationHandle op_Explicit(Handle handle) { }

	public static MethodDebugInformationHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(MethodDebugInformationHandle handle) { }

	public static EntityHandle op_Implicit(MethodDebugInformationHandle handle) { }

	public static bool op_Inequality(MethodDebugInformationHandle left, MethodDebugInformationHandle right) { }

	public MethodDefinitionHandle ToDefinitionHandle() { }

}

