namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class ForceInt64BlockArrayFormatter : IMessagePackFormatter<Int64[]>, IMessagePackFormatter
{
	public static readonly ForceInt64BlockArrayFormatter Instance; //Field offset: 0x0

	private static ForceInt64BlockArrayFormatter() { }

	private ForceInt64BlockArrayFormatter() { }

	public override Int64[] Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Int64[] value, IFormatterResolver formatterResolver) { }

}

