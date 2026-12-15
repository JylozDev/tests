namespace Framework.Replication.Collection;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public sealed class IndexedQueue
{
	private const int _minCapacity = 4; //Field offset: 0x0
	private T[] _items; //Field offset: 0x0
	private int _head; //Field offset: 0x0
	private int _count; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 4
	}

	[IsReadOnly]
	public T Item
	{
		 get { } //Length: 76
	}

	public IndexedQueue`1() { }

	public void Clear() { }

	public void Dequeue() { }

	public void Enqueue(T item) { }

	public int get_Count() { }

	public T get_Item(int index) { }

	private void Grow() { }

	public void RemoveLast() { }

}

