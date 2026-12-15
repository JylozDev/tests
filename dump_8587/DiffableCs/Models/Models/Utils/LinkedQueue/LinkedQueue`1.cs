namespace Models.Utils.LinkedQueue;

public class LinkedQueue : ILinkedQueue<T>
{
	private readonly LinkedList<T> _queue; //Field offset: 0x0
	private readonly Dictionary<T, LinkedListNode`1<T>> _nodes; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 26
	}

	public LinkedQueue`1() { }

	public override void Add(T model) { }

	public override void Clear() { }

	public override T ClosestEnd() { }

	public override bool Contains(T model) { }

	public override int get_Count() { }

	public override Enumerator<T> GetEnumerator() { }

	public override bool IsEmpty() { }

	public override void Remove(T model) { }

}

