namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct AssemblyFileHandle : IEquatable<AssemblyFileHandle>
{
	private const uint tokenType = 637534208; //Field offset: 0x0
	private const byte tokenTypeSmall = 38; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	private AssemblyFileHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(AssemblyFileHandle other) { }

	internal static AssemblyFileHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(AssemblyFileHandle left, AssemblyFileHandle right) { }

	public static AssemblyFileHandle op_Explicit(Handle handle) { }

	public static AssemblyFileHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(AssemblyFileHandle handle) { }

	public static EntityHandle op_Implicit(AssemblyFileHandle handle) { }

	public static bool op_Inequality(AssemblyFileHandle left, AssemblyFileHandle right) { }

}

