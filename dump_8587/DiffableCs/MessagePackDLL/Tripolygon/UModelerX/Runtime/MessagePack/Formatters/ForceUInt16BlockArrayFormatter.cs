namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class ForceUInt16BlockArrayFormatter : IMessagePackFormatter<UInt16[]>, IMessagePackFormatter
{
	public static readonly ForceUInt16BlockArrayFormatter Instance; //Field offset: 0x0

	private static ForceUInt16BlockArrayFormatter() { }

	private ForceUInt16BlockArrayFormatter() { }

	public override UInt16[] Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, UInt16[] value, IFormatterResolver formatterResolver) { }

}

