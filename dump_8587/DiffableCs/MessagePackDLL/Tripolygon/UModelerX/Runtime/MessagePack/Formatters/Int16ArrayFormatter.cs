namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class Int16ArrayFormatter : IMessagePackFormatter<Int16[]>, IMessagePackFormatter
{
	public static readonly Int16ArrayFormatter Instance; //Field offset: 0x0

	private static Int16ArrayFormatter() { }

	private Int16ArrayFormatter() { }

	public override Int16[] Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Int16[] value, IFormatterResolver formatterResolver) { }

}

