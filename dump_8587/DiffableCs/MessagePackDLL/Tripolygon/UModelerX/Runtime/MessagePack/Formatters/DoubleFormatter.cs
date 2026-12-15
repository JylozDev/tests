namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class DoubleFormatter : IMessagePackFormatter<Double>, IMessagePackFormatter
{
	public static readonly DoubleFormatter Instance; //Field offset: 0x0

	private static DoubleFormatter() { }

	private DoubleFormatter() { }

	public override double Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, double value, IFormatterResolver formatterResolver) { }

}

