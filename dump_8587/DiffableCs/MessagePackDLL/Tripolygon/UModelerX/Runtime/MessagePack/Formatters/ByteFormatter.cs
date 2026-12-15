namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class ByteFormatter : IMessagePackFormatter<Byte>, IMessagePackFormatter
{
	public static readonly ByteFormatter Instance; //Field offset: 0x0

	private static ByteFormatter() { }

	private ByteFormatter() { }

	public override byte Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, byte value, IFormatterResolver formatterResolver) { }

}

