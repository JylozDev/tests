namespace Core;

[DefaultMember("Item")]
public class TimelineList
{
	private readonly T[] _array; //Field offset: 0x0
	private int _firstIndex; //Field offset: 0x0
	private int _lastIndex; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 72
	}

	private int FirstIndex
	{
		private get { } //Length: 4
		private set { } //Length: 33
	}

	public T Item
	{
		 get { } //Length: 337
		 set { } //Length: 333
	}

	public T Last
	{
		 get { } //Length: 281
	}

	private int LastIndex
	{
		private get { } //Length: 4
		private set { } //Length: 33
	}

	public TimelineList`1(int capacity) { }

	public void AddLast(T item) { }

	public int get_Count() { }

	private int get_FirstIndex() { }

	public T get_Item(int index) { }

	public T get_Last() { }

	private int get_LastIndex() { }

	public void RemoveFirst() { }

	public void ReplaceFirst(T item) { }

	private void set_FirstIndex(int value) { }

	public void set_Item(int index, T value) { }

	private void set_LastIndex(int value) { }

}

