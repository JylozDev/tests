namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class IgnoreFormatter : IMessagePackFormatter<T>, IMessagePackFormatter
{

	public IgnoreFormatter`1() { }

	public override T Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, T value, IFormatterResolver formatterResolver) { }

}

