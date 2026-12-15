namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

internal class Grouping : IGrouping<TKey, TElement>, IEnumerable<TElement>, IEnumerable
{
	private readonly TKey key; //Field offset: 0x0
	private readonly IEnumerable<TElement> elements; //Field offset: 0x0

	public override TKey Key
	{
		 get { } //Length: 168
	}

	public Grouping`2(TKey key, IEnumerable<TElement> elements) { }

	public override TKey get_Key() { }

	public override IEnumerator<TElement> GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

