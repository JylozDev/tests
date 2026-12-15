namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class ForceSByteBlockFormatter : IMessagePackFormatter<SByte>, IMessagePackFormatter
{
	public static readonly ForceSByteBlockFormatter Instance; //Field offset: 0x0

	private static ForceSByteBlockFormatter() { }

	private ForceSByteBlockFormatter() { }

	public override sbyte Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, sbyte value, IFormatterResolver formatterResolver) { }

}

