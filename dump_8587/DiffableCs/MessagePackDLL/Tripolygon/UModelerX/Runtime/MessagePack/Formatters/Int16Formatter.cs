namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class Int16Formatter : IMessagePackFormatter<Int16>, IMessagePackFormatter
{
	public static readonly Int16Formatter Instance; //Field offset: 0x0

	private static Int16Formatter() { }

	private Int16Formatter() { }

	public override short Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, short value, IFormatterResolver formatterResolver) { }

}

