namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct ModuleReferenceHandle : IEquatable<ModuleReferenceHandle>
{
	private const uint tokenType = 436207616; //Field offset: 0x0
	private const byte tokenTypeSmall = 26; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	private ModuleReferenceHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(ModuleReferenceHandle other) { }

	internal static ModuleReferenceHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(ModuleReferenceHandle left, ModuleReferenceHandle right) { }

	public static ModuleReferenceHandle op_Explicit(Handle handle) { }

	public static ModuleReferenceHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(ModuleReferenceHandle handle) { }

	public static EntityHandle op_Implicit(ModuleReferenceHandle handle) { }

	public static bool op_Inequality(ModuleReferenceHandle left, ModuleReferenceHandle right) { }

}

