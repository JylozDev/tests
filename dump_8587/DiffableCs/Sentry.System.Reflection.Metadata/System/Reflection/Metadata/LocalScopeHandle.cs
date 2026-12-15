namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct LocalScopeHandle : IEquatable<LocalScopeHandle>
{
	private const uint tokenType = 838860800; //Field offset: 0x0
	private const byte tokenTypeSmall = 50; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	private LocalScopeHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(LocalScopeHandle other) { }

	internal static LocalScopeHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(LocalScopeHandle left, LocalScopeHandle right) { }

	public static LocalScopeHandle op_Explicit(Handle handle) { }

	public static LocalScopeHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(LocalScopeHandle handle) { }

	public static EntityHandle op_Implicit(LocalScopeHandle handle) { }

	public static bool op_Inequality(LocalScopeHandle left, LocalScopeHandle right) { }

}

