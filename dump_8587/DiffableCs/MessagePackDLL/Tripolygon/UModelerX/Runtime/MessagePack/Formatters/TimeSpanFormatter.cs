namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class TimeSpanFormatter : IMessagePackFormatter<TimeSpan>, IMessagePackFormatter
{
	public static readonly IMessagePackFormatter<TimeSpan> Instance; //Field offset: 0x0

	private static TimeSpanFormatter() { }

	private TimeSpanFormatter() { }

	public override TimeSpan Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, TimeSpan value, IFormatterResolver formatterResolver) { }

}

