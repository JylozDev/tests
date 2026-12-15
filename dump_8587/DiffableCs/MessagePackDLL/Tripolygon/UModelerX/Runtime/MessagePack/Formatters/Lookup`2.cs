namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

[DefaultMember("Item")]
internal class Lookup : ILookup<TKey, TElement>, IEnumerable<IGrouping`2<TKey, TElement>>, IEnumerable
{
	private readonly Dictionary<TKey, IGrouping`2<TKey, TElement>> groupings; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 46
	}

	public override IEnumerable<TElement> Item
	{
		 get { } //Length: 231
	}

	public Lookup`2(Dictionary<TKey, IGrouping`2<TKey, TElement>> groupings) { }

	public override bool Contains(TKey key) { }

	public override int get_Count() { }

	public override IEnumerable<TElement> get_Item(TKey key) { }

	public override IEnumerator<IGrouping`2<TKey, TElement>> GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

