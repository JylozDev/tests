namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class CharArrayFormatter : IMessagePackFormatter<Char[]>, IMessagePackFormatter
{
	public static readonly CharArrayFormatter Instance; //Field offset: 0x0

	private static CharArrayFormatter() { }

	private CharArrayFormatter() { }

	public override Char[] Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Char[] value, IFormatterResolver formatterResolver) { }

}

