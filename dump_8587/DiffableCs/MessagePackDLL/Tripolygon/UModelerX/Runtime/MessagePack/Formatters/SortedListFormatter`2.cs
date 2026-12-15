namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class SortedListFormatter : DictionaryFormatterBase<TKey, TValue, SortedList`2<TKey, TValue>, SortedList`2<TKey, TValue>>
{

	public SortedListFormatter`2() { }

	protected virtual void Add(SortedList<TKey, TValue> collection, int index, TKey key, TValue value) { }

	protected virtual SortedList<TKey, TValue> Complete(SortedList<TKey, TValue> intermediateCollection) { }

	protected virtual SortedList<TKey, TValue> Create(int count) { }

}

