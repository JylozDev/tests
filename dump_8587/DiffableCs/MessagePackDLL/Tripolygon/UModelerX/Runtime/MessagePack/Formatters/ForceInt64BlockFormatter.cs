namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class ForceInt64BlockFormatter : IMessagePackFormatter<Int64>, IMessagePackFormatter
{
	public static readonly ForceInt64BlockFormatter Instance; //Field offset: 0x0

	private static ForceInt64BlockFormatter() { }

	private ForceInt64BlockFormatter() { }

	public override long Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, long value, IFormatterResolver formatterResolver) { }

}

