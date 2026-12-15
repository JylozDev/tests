namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class DecimalFormatter : IMessagePackFormatter<Decimal>, IMessagePackFormatter
{
	public static readonly DecimalFormatter Instance; //Field offset: 0x0

	private static DecimalFormatter() { }

	private DecimalFormatter() { }

	public override decimal Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, decimal value, IFormatterResolver formatterResolver) { }

}

