namespace Core.Collections;

[DefaultMember("Item")]
public class CircularBuffer
{
	private readonly T[] _items; //Field offset: 0x0
	private int _head; //Field offset: 0x0
	private int _count; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 26
	}

	public int Count
	{
		 get { } //Length: 4
	}

	public T Item
	{
		 get { } //Length: 256
	}

	public CircularBuffer`1(int capacity) { }

	public void Add(T item) { }

	public void Clear() { }

	public int get_Capacity() { }

	public int get_Count() { }

	public T get_Item(int index) { }

	public bool TryGet(out T item) { }

}

