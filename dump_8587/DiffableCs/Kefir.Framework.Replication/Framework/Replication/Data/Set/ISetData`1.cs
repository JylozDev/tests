namespace Framework.Replication.Data.Set;

[NullableContext(1)]
public interface ISetData : IData, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
{

	public bool Add(T item) { }

	public void Clear() { }

	public bool Contains(T item) { }

	public bool Remove(T item) { }

}

