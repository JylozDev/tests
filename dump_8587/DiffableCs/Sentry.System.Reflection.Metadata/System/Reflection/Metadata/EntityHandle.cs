namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct EntityHandle : IEquatable<EntityHandle>
{
	public static readonly ModuleDefinitionHandle ModuleDefinition; //Field offset: 0x0
	public static readonly AssemblyDefinitionHandle AssemblyDefinition; //Field offset: 0x4
	private readonly uint _vToken; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 10
	}

	internal bool IsVirtual
	{
		internal get { } //Length: 10
	}

	public HandleKind Kind
	{
		 get { } //Length: 70
	}

	internal int RowId
	{
		internal get { } //Length: 8
	}

	internal uint SpecificHandleValue
	{
		internal get { } //Length: 8
	}

	internal int Token
	{
		internal get { } //Length: 3
	}

	internal uint Type
	{
		internal get { } //Length: 8
	}

	internal uint VType
	{
		internal get { } //Length: 8
	}

	private static EntityHandle() { }

	internal EntityHandle(uint vToken) { }

	internal static int Compare(EntityHandle left, EntityHandle right) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(EntityHandle other) { }

	public bool get_IsNil() { }

	internal bool get_IsVirtual() { }

	public HandleKind get_Kind() { }

	internal int get_RowId() { }

	internal uint get_SpecificHandleValue() { }

	internal int get_Token() { }

	internal uint get_Type() { }

	internal uint get_VType() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(EntityHandle left, EntityHandle right) { }

	public static EntityHandle op_Explicit(Handle handle) { }

	public static Handle op_Implicit(EntityHandle handle) { }

	public static bool op_Inequality(EntityHandle left, EntityHandle right) { }

}

