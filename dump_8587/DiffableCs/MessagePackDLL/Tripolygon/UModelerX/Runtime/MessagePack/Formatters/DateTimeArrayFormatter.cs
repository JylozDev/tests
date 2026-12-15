namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class DateTimeArrayFormatter : IMessagePackFormatter<DateTime[]>, IMessagePackFormatter
{
	public static readonly DateTimeArrayFormatter Instance; //Field offset: 0x0

	private static DateTimeArrayFormatter() { }

	private DateTimeArrayFormatter() { }

	public override DateTime[] Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, DateTime[] value, IFormatterResolver formatterResolver) { }

}

