namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class DateTimeOffsetFormatter : IMessagePackFormatter<DateTimeOffset>, IMessagePackFormatter
{
	public static readonly IMessagePackFormatter<DateTimeOffset> Instance; //Field offset: 0x0

	private static DateTimeOffsetFormatter() { }

	private DateTimeOffsetFormatter() { }

	public override DateTimeOffset Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, DateTimeOffset value, IFormatterResolver formatterResolver) { }

}

