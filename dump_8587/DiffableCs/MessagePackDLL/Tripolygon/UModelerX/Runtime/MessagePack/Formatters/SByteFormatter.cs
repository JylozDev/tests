namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class SByteFormatter : IMessagePackFormatter<SByte>, IMessagePackFormatter
{
	public static readonly SByteFormatter Instance; //Field offset: 0x0

	private static SByteFormatter() { }

	private SByteFormatter() { }

	public override sbyte Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, sbyte value, IFormatterResolver formatterResolver) { }

}

