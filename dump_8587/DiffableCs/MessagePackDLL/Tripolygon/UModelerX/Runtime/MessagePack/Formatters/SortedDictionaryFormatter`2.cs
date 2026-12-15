namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class SortedDictionaryFormatter : DictionaryFormatterBase<TKey, TValue, SortedDictionary`2<TKey, TValue>, SortedDictionary`2<TKey, TValue>>
{

	public SortedDictionaryFormatter`2() { }

	protected virtual void Add(SortedDictionary<TKey, TValue> collection, int index, TKey key, TValue value) { }

	protected virtual SortedDictionary<TKey, TValue> Complete(SortedDictionary<TKey, TValue> intermediateCollection) { }

	protected virtual SortedDictionary<TKey, TValue> Create(int count) { }

}

