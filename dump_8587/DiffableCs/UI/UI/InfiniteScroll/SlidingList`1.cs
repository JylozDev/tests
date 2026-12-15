namespace UI.InfiniteScroll;

[DefaultMember("Item")]
public class SlidingList
{
	private readonly T[] _array; //Field offset: 0x0
	private int _firstIndex; //Field offset: 0x0
	private int _lastIndex; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 26
	}

	public int Count
	{
		 get { } //Length: 72
	}

	private int FirstIndex
	{
		private get { } //Length: 4
		private set { } //Length: 40
	}

	public T Item
	{
		 get { } //Length: 549
		 set { } //Length: 546
	}

	public T Last
	{
		 get { } //Length: 508
	}

	private int LastIndex
	{
		private get { } //Length: 4
		private set { } //Length: 40
	}

	public SlidingList`1(int capacity) { }

	public void AddFirst(T item) { }

	public void AddLast(T item) { }

	public T Get(int index) { }

	public int get_Capacity() { }

	public int get_Count() { }

	private int get_FirstIndex() { }

	public T get_Item(int index) { }

	public T get_Last() { }

	private int get_LastIndex() { }

	public void RemoveFirst() { }

	public void RemoveLast() { }

	private void set_FirstIndex(int value) { }

	public void set_Item(int index, T value) { }

	private void set_LastIndex(int value) { }

}

