namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class ForceInt32BlockFormatter : IMessagePackFormatter<Int32>, IMessagePackFormatter
{
	public static readonly ForceInt32BlockFormatter Instance; //Field offset: 0x0

	private static ForceInt32BlockFormatter() { }

	private ForceInt32BlockFormatter() { }

	public override int Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, int value, IFormatterResolver formatterResolver) { }

}

