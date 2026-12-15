namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class DateTimeFormatter : IMessagePackFormatter<DateTime>, IMessagePackFormatter
{
	public static readonly DateTimeFormatter Instance; //Field offset: 0x0

	private static DateTimeFormatter() { }

	private DateTimeFormatter() { }

	public override DateTime Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, DateTime value, IFormatterResolver formatterResolver) { }

}

