namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct TypeLayout
{
	private readonly int _size; //Field offset: 0x0
	private readonly int _packingSize; //Field offset: 0x4

	public bool IsDefault
	{
		 get { } //Length: 16
	}

	public int PackingSize
	{
		 get { } //Length: 4
	}

	public int Size
	{
		 get { } //Length: 3
	}

	public TypeLayout(int size, int packingSize) { }

	public bool get_IsDefault() { }

	public int get_PackingSize() { }

	public int get_Size() { }

}

