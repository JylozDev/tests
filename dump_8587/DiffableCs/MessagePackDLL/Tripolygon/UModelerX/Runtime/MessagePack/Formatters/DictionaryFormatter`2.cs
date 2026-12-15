namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class DictionaryFormatter : DictionaryFormatterBase<TKey, TValue, Dictionary`2<TKey, TValue>, Dictionary`2<TKey, TValue>>
{

	public DictionaryFormatter`2() { }

	protected virtual void Add(Dictionary<TKey, TValue> collection, int index, TKey key, TValue value) { }

	protected virtual Dictionary<TKey, TValue> Complete(Dictionary<TKey, TValue> intermediateCollection) { }

	protected virtual Dictionary<TKey, TValue> Create(int count) { }

}

