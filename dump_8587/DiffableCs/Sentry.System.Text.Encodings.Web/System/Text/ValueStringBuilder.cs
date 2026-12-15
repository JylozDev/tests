namespace System.Text;

[DefaultMember("Item")]
[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
internal struct ValueStringBuilder
{
	private Char[] _arrayToReturnToPool; //Field offset: 0x0
	private Span<Char> _chars; //Field offset: 0x8
	private int _pos; //Field offset: 0x18

	public int Capacity
	{
		 get { } //Length: 968
	}

	public char Item
	{
		 get { } //Length: 30
	}

	public int Length
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public Span<Char> RawChars
	{
		 get { } //Length: 11
	}

	public ValueStringBuilder(Span<Char> initialBuffer) { }

	public ValueStringBuilder(int initialCapacity) { }

	public void Append(ReadOnlySpan<Char> value) { }

	public void Append(Char* value, int length) { }

	public void Append(char c, int count) { }

	public void Append(string s) { }

	public void Append(char c) { }

	private void AppendSlow(string s) { }

	public Span<Char> AppendSpan(int length) { }

	public ReadOnlySpan<Char> AsSpan(int start, int length) { }

	public ReadOnlySpan<Char> AsSpan() { }

	public ReadOnlySpan<Char> AsSpan(int start) { }

	public ReadOnlySpan<Char> AsSpan(bool terminate) { }

	public void Dispose() { }

	public void EnsureCapacity(int capacity) { }

	public int get_Capacity() { }

	public char get_Item(int index) { }

	public int get_Length() { }

	public Span<Char> get_RawChars() { }

	public char GetPinnableReference(bool terminate) { }

	public char GetPinnableReference() { }

	private void Grow(int additionalCapacityBeyondPos) { }

	private void GrowAndAppend(char c) { }

	public void Insert(int index, char value, int count) { }

	public void Insert(int index, string s) { }

	public void set_Length(int value) { }

	public virtual string ToString() { }

	public bool TryCopyTo(Span<Char> destination, out int charsWritten) { }

}

