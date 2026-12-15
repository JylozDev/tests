namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class Int32Formatter : IMessagePackFormatter<Int32>, IMessagePackFormatter
{
	public static readonly Int32Formatter Instance; //Field offset: 0x0

	private static Int32Formatter() { }

	private Int32Formatter() { }

	public override int Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, int value, IFormatterResolver formatterResolver) { }

}

