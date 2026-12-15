namespace Framework.Replication.Data.List;

[NullableContext(1)]
public interface IListData : IData, IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>
{

	public T Add() { }

	public void Clear() { }

	public bool Contains(T item) { }

	public int IndexOf(T item) { }

	public void RemoveLast() { }

}

