namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct MemberReferenceHandle : IEquatable<MemberReferenceHandle>
{
	private const uint tokenType = 167772160; //Field offset: 0x0
	private const byte tokenTypeSmall = 10; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	private MemberReferenceHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(MemberReferenceHandle other) { }

	internal static MemberReferenceHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(MemberReferenceHandle left, MemberReferenceHandle right) { }

	public static MemberReferenceHandle op_Explicit(Handle handle) { }

	public static MemberReferenceHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(MemberReferenceHandle handle) { }

	public static EntityHandle op_Implicit(MemberReferenceHandle handle) { }

	public static bool op_Inequality(MemberReferenceHandle left, MemberReferenceHandle right) { }

}

