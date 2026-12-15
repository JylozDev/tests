namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public abstract class DictionaryFormatterBase : IMessagePackFormatter<TDictionary>, IMessagePackFormatter
{

	protected DictionaryFormatterBase`4() { }

	protected abstract void Add(TIntermediate collection, int index, TKey key, TValue value) { }

	protected abstract TDictionary Complete(TIntermediate intermediateCollection) { }

	protected abstract TIntermediate Create(int count) { }

	public override TDictionary Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, TDictionary value, IFormatterResolver formatterResolver) { }

}

