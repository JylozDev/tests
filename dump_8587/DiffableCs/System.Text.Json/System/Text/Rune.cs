namespace System.Text;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
[IsReadOnly]
internal struct Rune : IComparable, IComparable<Rune>, IEquatable<Rune>
{
	private readonly uint _value; //Field offset: 0x0

	public bool IsAscii
	{
		 get { } //Length: 7
	}

	public bool IsBmp
	{
		 get { } //Length: 10
	}

	public int Value
	{
		 get { } //Length: 3
	}

	public Rune(int value) { }

	[CLSCompliant(False)]
	public Rune(uint value) { }

	public override int CompareTo(Rune other) { }

	public virtual bool Equals(object obj) { }

	public override bool Equals(Rune other) { }

	public bool get_IsAscii() { }

	public bool get_IsBmp() { }

	public int get_Value() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(Rune left, Rune right) { }

	private override int System.IComparable.CompareTo(object obj) { }

	public virtual string ToString() { }

	public bool TryEncodeToUtf8(Span<Byte> destination, out int bytesWritten) { }

	private static bool TryEncodeToUtf8(Rune value, Span<Byte> destination, out int bytesWritten) { }

}

