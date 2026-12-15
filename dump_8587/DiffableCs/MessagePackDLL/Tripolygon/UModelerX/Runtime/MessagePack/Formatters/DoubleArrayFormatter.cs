namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class DoubleArrayFormatter : IMessagePackFormatter<Double[]>, IMessagePackFormatter
{
	public static readonly DoubleArrayFormatter Instance; //Field offset: 0x0

	private static DoubleArrayFormatter() { }

	private DoubleArrayFormatter() { }

	public override Double[] Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Double[] value, IFormatterResolver formatterResolver) { }

}

