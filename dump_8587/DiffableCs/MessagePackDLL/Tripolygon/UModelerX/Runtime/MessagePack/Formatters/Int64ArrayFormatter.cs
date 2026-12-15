namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class Int64ArrayFormatter : IMessagePackFormatter<Int64[]>, IMessagePackFormatter
{
	public static readonly Int64ArrayFormatter Instance; //Field offset: 0x0

	private static Int64ArrayFormatter() { }

	private Int64ArrayFormatter() { }

	public override Int64[] Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Int64[] value, IFormatterResolver formatterResolver) { }

}

