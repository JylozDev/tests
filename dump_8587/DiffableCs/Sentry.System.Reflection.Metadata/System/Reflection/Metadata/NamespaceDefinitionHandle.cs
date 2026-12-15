namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct NamespaceDefinitionHandle : IEquatable<NamespaceDefinitionHandle>
{
	private readonly uint _value; //Field offset: 0x0

	internal bool HasFullName
	{
		internal get { } //Length: 10
	}

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal bool IsVirtual
	{
		internal get { } //Length: 10
	}

	private NamespaceDefinitionHandle(uint value) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(NamespaceDefinitionHandle other) { }

	internal static NamespaceDefinitionHandle FromFullNameOffset(int stringHeapOffset) { }

	internal static NamespaceDefinitionHandle FromVirtualIndex(uint virtualIndex) { }

	internal bool get_HasFullName() { }

	public bool get_IsNil() { }

	internal bool get_IsVirtual() { }

	internal StringHandle GetFullName() { }

	public virtual int GetHashCode() { }

	internal int GetHeapOffset() { }

	public static bool op_Equality(NamespaceDefinitionHandle left, NamespaceDefinitionHandle right) { }

	public static NamespaceDefinitionHandle op_Explicit(Handle handle) { }

	public static Handle op_Implicit(NamespaceDefinitionHandle handle) { }

	public static bool op_Inequality(NamespaceDefinitionHandle left, NamespaceDefinitionHandle right) { }

}

