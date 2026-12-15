namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class UInt64ArrayFormatter : IMessagePackFormatter<UInt64[]>, IMessagePackFormatter
{
	public static readonly UInt64ArrayFormatter Instance; //Field offset: 0x0

	private static UInt64ArrayFormatter() { }

	private UInt64ArrayFormatter() { }

	public override UInt64[] Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, UInt64[] value, IFormatterResolver formatterResolver) { }

}

