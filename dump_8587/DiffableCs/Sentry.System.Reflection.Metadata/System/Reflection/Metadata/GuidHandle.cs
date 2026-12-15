namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct GuidHandle : IEquatable<GuidHandle>
{
	private readonly int _index; //Field offset: 0x0

	internal int Index
	{
		internal get { } //Length: 3
	}

	public bool IsNil
	{
		 get { } //Length: 7
	}

	private GuidHandle(int index) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(GuidHandle other) { }

	internal static GuidHandle FromIndex(int heapIndex) { }

	internal int get_Index() { }

	public bool get_IsNil() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(GuidHandle left, GuidHandle right) { }

	public static GuidHandle op_Explicit(Handle handle) { }

	public static Handle op_Implicit(GuidHandle handle) { }

	public static bool op_Inequality(GuidHandle left, GuidHandle right) { }

}

