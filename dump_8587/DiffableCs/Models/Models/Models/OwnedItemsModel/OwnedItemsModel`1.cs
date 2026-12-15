namespace Models.Models.OwnedItemsModel;

public class OwnedItemsModel : IOwnedItemsModel<T>, IEnumerable<T>, IEnumerable
{
	private readonly SetData<T> _data; //Field offset: 0x0

	public OwnedItemsModel`1(SetData<T> data) { }

	public override void Add(T item) { }

	public override void Clear() { }

	public override bool Contains(T item) { }

	public override IEnumerator<T> GetEnumerator() { }

	public override bool Remove(T item) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

