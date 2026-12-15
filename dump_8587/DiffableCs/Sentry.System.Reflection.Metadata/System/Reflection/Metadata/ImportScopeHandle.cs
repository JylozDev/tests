namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct ImportScopeHandle : IEquatable<ImportScopeHandle>
{
	private const uint tokenType = 889192448; //Field offset: 0x0
	private const byte tokenTypeSmall = 53; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	private ImportScopeHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(ImportScopeHandle other) { }

	internal static ImportScopeHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(ImportScopeHandle left, ImportScopeHandle right) { }

	public static ImportScopeHandle op_Explicit(Handle handle) { }

	public static ImportScopeHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(ImportScopeHandle handle) { }

	public static EntityHandle op_Implicit(ImportScopeHandle handle) { }

	public static bool op_Inequality(ImportScopeHandle left, ImportScopeHandle right) { }

}

