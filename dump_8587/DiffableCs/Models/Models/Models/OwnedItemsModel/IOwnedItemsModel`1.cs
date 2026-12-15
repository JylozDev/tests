namespace Models.Models.OwnedItemsModel;

public interface IOwnedItemsModel : IEnumerable<T>, IEnumerable
{

	public void Add(T item) { }

	public void Clear() { }

	public bool Contains(T item) { }

	public bool Remove(T item) { }

}

