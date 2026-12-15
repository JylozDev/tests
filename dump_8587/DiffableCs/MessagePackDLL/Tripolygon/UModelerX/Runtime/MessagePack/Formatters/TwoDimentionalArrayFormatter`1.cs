namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class TwoDimentionalArrayFormatter : IMessagePackFormatter<T[2]>, IMessagePackFormatter
{
	private const int ArrayLength = 3; //Field offset: 0x0

	public TwoDimentionalArrayFormatter`1() { }

	public override T[2] Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, T[2] value, IFormatterResolver formatterResolver) { }

}

