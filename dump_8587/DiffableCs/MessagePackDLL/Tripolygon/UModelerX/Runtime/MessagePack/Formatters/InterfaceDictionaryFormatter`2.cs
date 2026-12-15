namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class InterfaceDictionaryFormatter : DictionaryFormatterBase<TKey, TValue, Dictionary`2<TKey, TValue>, IDictionary`2<TKey, TValue>>
{

	public InterfaceDictionaryFormatter`2() { }

	protected virtual void Add(Dictionary<TKey, TValue> collection, int index, TKey key, TValue value) { }

	protected virtual IDictionary<TKey, TValue> Complete(Dictionary<TKey, TValue> intermediateCollection) { }

	protected virtual Dictionary<TKey, TValue> Create(int count) { }

}

