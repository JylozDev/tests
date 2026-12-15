namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class ForceUInt32BlockFormatter : IMessagePackFormatter<UInt32>, IMessagePackFormatter
{
	public static readonly ForceUInt32BlockFormatter Instance; //Field offset: 0x0

	private static ForceUInt32BlockFormatter() { }

	private ForceUInt32BlockFormatter() { }

	public override uint Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, uint value, IFormatterResolver formatterResolver) { }

}

