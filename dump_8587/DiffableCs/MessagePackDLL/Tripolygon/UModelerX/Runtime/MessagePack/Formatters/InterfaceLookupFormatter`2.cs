namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class InterfaceLookupFormatter : CollectionFormatterBase<IGrouping`2<TKey, TElement>, Dictionary`2<TKey, IGrouping`2<TKey, TElement>>, ILookup`2<TKey, TElement>>
{

	public InterfaceLookupFormatter`2() { }

	protected virtual void Add(Dictionary<TKey, IGrouping`2<TKey, TElement>> collection, int index, IGrouping<TKey, TElement> value) { }

	protected virtual ILookup<TKey, TElement> Complete(Dictionary<TKey, IGrouping`2<TKey, TElement>> intermediateCollection) { }

	protected virtual Dictionary<TKey, IGrouping`2<TKey, TElement>> Create(int count) { }

}

