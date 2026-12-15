namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class KeyValuePairFormatter : IMessagePackFormatter<KeyValuePair`2<TKey, TValue>>, IMessagePackFormatter
{

	public KeyValuePairFormatter`2() { }

	public override KeyValuePair<TKey, TValue> Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, KeyValuePair<TKey, TValue> value, IFormatterResolver formatterResolver) { }

}

