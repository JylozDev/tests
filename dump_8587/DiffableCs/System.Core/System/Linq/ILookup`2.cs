namespace System.Linq;

[DefaultMember("Item")]
public interface ILookup : IEnumerable<IGrouping`2<TKey, TElement>>, IEnumerable
{

	public IEnumerable<TElement> Item
	{
		 get { } //Length: 0
	}

	public IEnumerable<TElement> get_Item(TKey key) { }

}

