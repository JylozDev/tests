namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class ForceSByteBlockArrayFormatter : IMessagePackFormatter<SByte[]>, IMessagePackFormatter
{
	public static readonly ForceSByteBlockArrayFormatter Instance; //Field offset: 0x0

	private static ForceSByteBlockArrayFormatter() { }

	private ForceSByteBlockArrayFormatter() { }

	public override SByte[] Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, SByte[] value, IFormatterResolver formatterResolver) { }

}

