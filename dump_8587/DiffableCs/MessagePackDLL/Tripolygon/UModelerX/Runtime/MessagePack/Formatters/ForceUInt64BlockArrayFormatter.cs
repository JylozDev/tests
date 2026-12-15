namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class ForceUInt64BlockArrayFormatter : IMessagePackFormatter<UInt64[]>, IMessagePackFormatter
{
	public static readonly ForceUInt64BlockArrayFormatter Instance; //Field offset: 0x0

	private static ForceUInt64BlockArrayFormatter() { }

	private ForceUInt64BlockArrayFormatter() { }

	public override UInt64[] Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, UInt64[] value, IFormatterResolver formatterResolver) { }

}

