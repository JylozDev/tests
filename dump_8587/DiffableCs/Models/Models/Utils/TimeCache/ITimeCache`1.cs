namespace Models.Utils.TimeCache;

public interface ITimeCache
{

	public void Add(long now, T item) { }

	public void Remove(T item) { }

	public bool TryGetItemToRemove(long now, out T item) { }

}

