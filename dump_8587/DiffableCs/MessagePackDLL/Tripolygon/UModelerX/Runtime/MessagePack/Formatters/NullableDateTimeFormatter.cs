namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class NullableDateTimeFormatter : IMessagePackFormatter<Nullable`1<DateTime>>, IMessagePackFormatter
{
	public static readonly NullableDateTimeFormatter Instance; //Field offset: 0x0

	private static NullableDateTimeFormatter() { }

	private NullableDateTimeFormatter() { }

	public override Nullable<DateTime> Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Nullable<DateTime> value, IFormatterResolver formatterResolver) { }

}

