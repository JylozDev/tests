namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class ForceUInt32BlockArrayFormatter : IMessagePackFormatter<UInt32[]>, IMessagePackFormatter
{
	public static readonly ForceUInt32BlockArrayFormatter Instance; //Field offset: 0x0

	private static ForceUInt32BlockArrayFormatter() { }

	private ForceUInt32BlockArrayFormatter() { }

	public override UInt32[] Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, UInt32[] value, IFormatterResolver formatterResolver) { }

}

