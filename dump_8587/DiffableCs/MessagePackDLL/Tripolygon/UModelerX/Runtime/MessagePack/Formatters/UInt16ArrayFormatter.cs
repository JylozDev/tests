namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class UInt16ArrayFormatter : IMessagePackFormatter<UInt16[]>, IMessagePackFormatter
{
	public static readonly UInt16ArrayFormatter Instance; //Field offset: 0x0

	private static UInt16ArrayFormatter() { }

	private UInt16ArrayFormatter() { }

	public override UInt16[] Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, UInt16[] value, IFormatterResolver formatterResolver) { }

}

