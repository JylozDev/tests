namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class NativeDateTimeArrayFormatter : IMessagePackFormatter<DateTime[]>, IMessagePackFormatter
{
	public static readonly NativeDateTimeArrayFormatter Instance; //Field offset: 0x0

	private static NativeDateTimeArrayFormatter() { }

	public NativeDateTimeArrayFormatter() { }

	public override DateTime[] Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, DateTime[] value, IFormatterResolver formatterResolver) { }

}

