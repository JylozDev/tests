namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class NullableDoubleFormatter : IMessagePackFormatter<Nullable`1<Double>>, IMessagePackFormatter
{
	public static readonly NullableDoubleFormatter Instance; //Field offset: 0x0

	private static NullableDoubleFormatter() { }

	private NullableDoubleFormatter() { }

	public override Nullable<Double> Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Nullable<Double> value, IFormatterResolver formatterResolver) { }

}

