namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class ByteArraySegmentFormatter : IMessagePackFormatter<ArraySegment`1<Byte>>, IMessagePackFormatter
{
	public static readonly ByteArraySegmentFormatter Instance; //Field offset: 0x0

	private static ByteArraySegmentFormatter() { }

	private ByteArraySegmentFormatter() { }

	public override ArraySegment<Byte> Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, ArraySegment<Byte> value, IFormatterResolver formatterResolver) { }

}

