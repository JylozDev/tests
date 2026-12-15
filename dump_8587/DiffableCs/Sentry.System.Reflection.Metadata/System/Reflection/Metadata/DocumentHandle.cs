namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct DocumentHandle : IEquatable<DocumentHandle>
{
	private const uint tokenType = 805306368; //Field offset: 0x0
	private const byte tokenTypeSmall = 48; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	private DocumentHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(DocumentHandle other) { }

	internal static DocumentHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(DocumentHandle left, DocumentHandle right) { }

	public static DocumentHandle op_Explicit(Handle handle) { }

	public static DocumentHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(DocumentHandle handle) { }

	public static EntityHandle op_Implicit(DocumentHandle handle) { }

	public static bool op_Inequality(DocumentHandle left, DocumentHandle right) { }

}

