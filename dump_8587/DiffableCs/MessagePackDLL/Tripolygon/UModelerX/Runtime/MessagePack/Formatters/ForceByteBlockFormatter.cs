namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class ForceByteBlockFormatter : IMessagePackFormatter<Byte>, IMessagePackFormatter
{
	public static readonly ForceByteBlockFormatter Instance; //Field offset: 0x0

	private static ForceByteBlockFormatter() { }

	private ForceByteBlockFormatter() { }

	public override byte Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, byte value, IFormatterResolver formatterResolver) { }

}

