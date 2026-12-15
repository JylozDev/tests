namespace Framework.Replication.Collection;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public sealed class RefList
{
	private const int _minCapacity = 4; //Field offset: 0x0
	private T[] _items; //Field offset: 0x0
	private int _count; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 4
	}

	public T Item
	{
		 get { } //Length: 58
	}

	public RefList`1() { }

	public int Add() { }

	public void Clear() { }

	public int get_Count() { }

	public T get_Item(int index) { }

}

