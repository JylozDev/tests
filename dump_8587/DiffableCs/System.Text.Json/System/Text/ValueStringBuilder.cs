namespace System.Text;

[DefaultMember("Item")]
[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
internal struct ValueStringBuilder
{
	private Char[] _arrayToReturnToPool; //Field offset: 0x0
	private Span<Char> _chars; //Field offset: 0x8
	private int _pos; //Field offset: 0x18

	public int Length
	{
		 get { } //Length: 4
	}

	public ValueStringBuilder(Span<Char> initialBuffer) { }

	public void Append(string s) { }

	private void AppendSlow(string s) { }

	public void Dispose() { }

	public int get_Length() { }

	private void Grow(int additionalCapacityBeyondPos) { }

	public virtual string ToString() { }

}

