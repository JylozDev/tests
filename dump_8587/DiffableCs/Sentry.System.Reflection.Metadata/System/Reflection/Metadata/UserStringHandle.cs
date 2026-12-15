namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct UserStringHandle : IEquatable<UserStringHandle>
{
	private readonly int _offset; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	private UserStringHandle(int offset) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(UserStringHandle other) { }

	internal static UserStringHandle FromOffset(int heapOffset) { }

	public bool get_IsNil() { }

	public virtual int GetHashCode() { }

	internal int GetHeapOffset() { }

	public static bool op_Equality(UserStringHandle left, UserStringHandle right) { }

	public static UserStringHandle op_Explicit(Handle handle) { }

	public static Handle op_Implicit(UserStringHandle handle) { }

	public static bool op_Inequality(UserStringHandle left, UserStringHandle right) { }

}

