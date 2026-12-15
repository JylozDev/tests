namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class UInt16Formatter : IMessagePackFormatter<UInt16>, IMessagePackFormatter
{
	public static readonly UInt16Formatter Instance; //Field offset: 0x0

	private static UInt16Formatter() { }

	private UInt16Formatter() { }

	public override ushort Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, ushort value, IFormatterResolver formatterResolver) { }

}

