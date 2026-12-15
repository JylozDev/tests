namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class NonGenericDictionaryFormatter : IMessagePackFormatter<T>, IMessagePackFormatter
{

	public NonGenericDictionaryFormatter`1() { }

	public override T Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, T value, IFormatterResolver formatterResolver) { }

}

