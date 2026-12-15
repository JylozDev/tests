namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class SByteArrayFormatter : IMessagePackFormatter<SByte[]>, IMessagePackFormatter
{
	public static readonly SByteArrayFormatter Instance; //Field offset: 0x0

	private static SByteArrayFormatter() { }

	private SByteArrayFormatter() { }

	public override SByte[] Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, SByte[] value, IFormatterResolver formatterResolver) { }

}

