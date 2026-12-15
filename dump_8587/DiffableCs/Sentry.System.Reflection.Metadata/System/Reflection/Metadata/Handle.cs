namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct Handle : IEquatable<Handle>
{
	public static readonly ModuleDefinitionHandle ModuleDefinition; //Field offset: 0x0
	public static readonly AssemblyDefinitionHandle AssemblyDefinition; //Field offset: 0x4
	private readonly int _value; //Field offset: 0x0
	private readonly byte _vType; //Field offset: 0x4

	internal uint EntityHandleType
	{
		internal get { } //Length: 74
	}

	internal uint EntityHandleValue
	{
		internal get { } //Length: 10
	}

	internal bool IsEntityOrUserStringHandle
	{
		internal get { } //Length: 75
	}

	internal bool IsHeapHandle
	{
		internal get { } //Length: 12
	}

	public bool IsNil
	{
		 get { } //Length: 15
	}

	internal bool IsVirtual
	{
		internal get { } //Length: 8
	}

	public HandleKind Kind
	{
		 get { } //Length: 86
	}

	internal int Offset
	{
		internal get { } //Length: 3
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	internal uint SpecificEntityHandleValue
	{
		internal get { } //Length: 13
	}

	internal int Token
	{
		internal get { } //Length: 10
	}

	internal uint Type
	{
		internal get { } //Length: 8
	}

	internal byte VType
	{
		internal get { } //Length: 5
	}

	private static Handle() { }

	internal Handle(byte vType, int value) { }

	internal static int Compare(Handle left, Handle right) { }

	public override bool Equals(Handle other) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	internal static Handle FromVToken(uint vToken) { }

	internal uint get_EntityHandleType() { }

	internal uint get_EntityHandleValue() { }

	internal bool get_IsEntityOrUserStringHandle() { }

	internal bool get_IsHeapHandle() { }

	public bool get_IsNil() { }

	internal bool get_IsVirtual() { }

	public HandleKind get_Kind() { }

	internal int get_Offset() { }

	internal int get_RowId() { }

	internal uint get_SpecificEntityHandleValue() { }

	internal int get_Token() { }

	internal uint get_Type() { }

	internal byte get_VType() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(Handle left, Handle right) { }

	public static bool op_Inequality(Handle left, Handle right) { }

}

