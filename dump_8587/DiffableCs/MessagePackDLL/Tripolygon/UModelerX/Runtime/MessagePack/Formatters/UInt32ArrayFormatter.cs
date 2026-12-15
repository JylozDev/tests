namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class UInt32ArrayFormatter : IMessagePackFormatter<UInt32[]>, IMessagePackFormatter
{
	public static readonly UInt32ArrayFormatter Instance; //Field offset: 0x0

	private static UInt32ArrayFormatter() { }

	private UInt32ArrayFormatter() { }

	public override UInt32[] Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, UInt32[] value, IFormatterResolver formatterResolver) { }

}

