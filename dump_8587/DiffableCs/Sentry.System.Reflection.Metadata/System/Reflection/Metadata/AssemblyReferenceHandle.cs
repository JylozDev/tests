namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct AssemblyReferenceHandle : IEquatable<AssemblyReferenceHandle>
{
	public enum VirtualIndex : int
	{
		System_Runtime = 0,
		System_Runtime_InteropServices_WindowsRuntime = 1,
		System_ObjectModel = 2,
		System_Runtime_WindowsRuntime = 3,
		System_Runtime_WindowsRuntime_UI_Xaml = 4,
		System_Numerics_Vectors = 5,
		Count = 6,
	}

	private const uint tokenType = 587202560; //Field offset: 0x0
	private const byte tokenTypeSmall = 35; //Field offset: 0x0
	private readonly uint _value; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal bool IsVirtual
	{
		internal get { } //Length: 10
	}

	internal int RowId
	{
		internal get { } //Length: 8
	}

	internal uint Value
	{
		internal get { } //Length: 3
	}

	private uint VToken
	{
		private get { } //Length: 8
	}

	private AssemblyReferenceHandle(uint value) { }

	public override bool Equals(AssemblyReferenceHandle other) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	internal static AssemblyReferenceHandle FromRowId(int rowId) { }

	internal static AssemblyReferenceHandle FromVirtualIndex(VirtualIndex virtualIndex) { }

	public bool get_IsNil() { }

	internal bool get_IsVirtual() { }

	internal int get_RowId() { }

	internal uint get_Value() { }

	private uint get_VToken() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(AssemblyReferenceHandle left, AssemblyReferenceHandle right) { }

	public static AssemblyReferenceHandle op_Explicit(EntityHandle handle) { }

	public static AssemblyReferenceHandle op_Explicit(Handle handle) { }

	public static EntityHandle op_Implicit(AssemblyReferenceHandle handle) { }

	public static Handle op_Implicit(AssemblyReferenceHandle handle) { }

	public static bool op_Inequality(AssemblyReferenceHandle left, AssemblyReferenceHandle right) { }

}

