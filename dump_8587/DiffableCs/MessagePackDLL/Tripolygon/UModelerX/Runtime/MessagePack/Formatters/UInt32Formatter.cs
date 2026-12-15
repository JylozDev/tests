namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class UInt32Formatter : IMessagePackFormatter<UInt32>, IMessagePackFormatter
{
	public static readonly UInt32Formatter Instance; //Field offset: 0x0

	private static UInt32Formatter() { }

	private UInt32Formatter() { }

	public override uint Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, uint value, IFormatterResolver formatterResolver) { }

}

