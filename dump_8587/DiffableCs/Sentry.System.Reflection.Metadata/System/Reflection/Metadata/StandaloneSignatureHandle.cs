namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct StandaloneSignatureHandle : IEquatable<StandaloneSignatureHandle>
{
	private const uint tokenType = 285212672; //Field offset: 0x0
	private const byte tokenTypeSmall = 17; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	private StandaloneSignatureHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(StandaloneSignatureHandle other) { }

	internal static StandaloneSignatureHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(StandaloneSignatureHandle left, StandaloneSignatureHandle right) { }

	public static StandaloneSignatureHandle op_Explicit(Handle handle) { }

	public static StandaloneSignatureHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(StandaloneSignatureHandle handle) { }

	public static EntityHandle op_Implicit(StandaloneSignatureHandle handle) { }

	public static bool op_Inequality(StandaloneSignatureHandle left, StandaloneSignatureHandle right) { }

}

