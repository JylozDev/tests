namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class ForceUInt64BlockFormatter : IMessagePackFormatter<UInt64>, IMessagePackFormatter
{
	public static readonly ForceUInt64BlockFormatter Instance; //Field offset: 0x0

	private static ForceUInt64BlockFormatter() { }

	private ForceUInt64BlockFormatter() { }

	public override ulong Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, ulong value, IFormatterResolver formatterResolver) { }

}

