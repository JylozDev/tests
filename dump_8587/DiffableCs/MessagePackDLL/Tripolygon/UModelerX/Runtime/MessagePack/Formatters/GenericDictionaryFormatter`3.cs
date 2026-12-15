namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class GenericDictionaryFormatter : DictionaryFormatterBase<TKey, TValue, TDictionary, TDictionary>
{

	public GenericDictionaryFormatter`3() { }

	protected virtual void Add(TDictionary collection, int index, TKey key, TValue value) { }

	protected virtual TDictionary Complete(TDictionary intermediateCollection) { }

	protected virtual TDictionary Create(int count) { }

}

