namespace Models.Utils.LinkedQueue;

public interface ILinkedQueue
{

	public int Count
	{
		 get { } //Length: 0
	}

	public void Add(T model) { }

	public void Clear() { }

	public T ClosestEnd() { }

	public bool Contains(T model) { }

	public int get_Count() { }

	public Enumerator<T> GetEnumerator() { }

	public bool IsEmpty() { }

	public void Remove(T model) { }

}

