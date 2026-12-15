namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class BitArrayFormatter : IMessagePackFormatter<BitArray>, IMessagePackFormatter
{
	public static readonly IMessagePackFormatter<BitArray> Instance; //Field offset: 0x0

	private static BitArrayFormatter() { }

	private BitArrayFormatter() { }

	public override BitArray Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, BitArray value, IFormatterResolver formatterResolver) { }

}

