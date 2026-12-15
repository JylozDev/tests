namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class Int64Formatter : IMessagePackFormatter<Int64>, IMessagePackFormatter
{
	public static readonly Int64Formatter Instance; //Field offset: 0x0

	private static Int64Formatter() { }

	private Int64Formatter() { }

	public override long Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, long value, IFormatterResolver formatterResolver) { }

}

