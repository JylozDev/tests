namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct BlobHandle : IEquatable<BlobHandle>
{
	public enum VirtualIndex : byte
	{
		Nil = 0,
		ContractPublicKeyToken = 1,
		ContractPublicKey = 2,
		AttributeUsage_AllowSingle = 3,
		AttributeUsage_AllowMultiple = 4,
		Count = 5,
	}

	internal const int TemplateParameterOffset_AttributeUsageTarget = 2; //Field offset: 0x0
	private readonly uint _value; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal bool IsVirtual
	{
		internal get { } //Length: 10
	}

	internal uint RawValue
	{
		internal get { } //Length: 3
	}

	private ushort VirtualValue
	{
		private get { } //Length: 6
	}

	private BlobHandle(uint value) { }

	public override bool Equals(BlobHandle other) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	internal static BlobHandle FromOffset(int heapOffset) { }

	internal static BlobHandle FromVirtualIndex(VirtualIndex virtualIndex, ushort virtualValue) { }

	public bool get_IsNil() { }

	internal bool get_IsVirtual() { }

	internal uint get_RawValue() { }

	private ushort get_VirtualValue() { }

	public virtual int GetHashCode() { }

	internal int GetHeapOffset() { }

	internal VirtualIndex GetVirtualIndex() { }

	public static bool op_Equality(BlobHandle left, BlobHandle right) { }

	public static BlobHandle op_Explicit(Handle handle) { }

	public static Handle op_Implicit(BlobHandle handle) { }

	public static bool op_Inequality(BlobHandle left, BlobHandle right) { }

	[NullableContext(1)]
	internal void SubstituteTemplateParameters(Byte[] blob) { }

}

