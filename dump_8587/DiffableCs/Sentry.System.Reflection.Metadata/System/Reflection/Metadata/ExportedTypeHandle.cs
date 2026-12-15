namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct ExportedTypeHandle : IEquatable<ExportedTypeHandle>
{
	private const uint tokenType = 654311424; //Field offset: 0x0
	private const byte tokenTypeSmall = 39; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	private ExportedTypeHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(ExportedTypeHandle other) { }

	internal static ExportedTypeHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(ExportedTypeHandle left, ExportedTypeHandle right) { }

	public static ExportedTypeHandle op_Explicit(Handle handle) { }

	public static ExportedTypeHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(ExportedTypeHandle handle) { }

	public static EntityHandle op_Implicit(ExportedTypeHandle handle) { }

	public static bool op_Inequality(ExportedTypeHandle left, ExportedTypeHandle right) { }

}

