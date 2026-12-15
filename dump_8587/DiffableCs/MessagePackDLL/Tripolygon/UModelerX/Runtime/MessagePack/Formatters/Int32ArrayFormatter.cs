namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class Int32ArrayFormatter : IMessagePackFormatter<Int32[]>, IMessagePackFormatter
{
	public static readonly Int32ArrayFormatter Instance; //Field offset: 0x0

	private static Int32ArrayFormatter() { }

	private Int32ArrayFormatter() { }

	public override Int32[] Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Int32[] value, IFormatterResolver formatterResolver) { }

}

