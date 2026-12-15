namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class ForceUInt16BlockFormatter : IMessagePackFormatter<UInt16>, IMessagePackFormatter
{
	public static readonly ForceUInt16BlockFormatter Instance; //Field offset: 0x0

	private static ForceUInt16BlockFormatter() { }

	private ForceUInt16BlockFormatter() { }

	public override ushort Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, ushort value, IFormatterResolver formatterResolver) { }

}

