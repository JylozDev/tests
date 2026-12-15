namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class UInt64Formatter : IMessagePackFormatter<UInt64>, IMessagePackFormatter
{
	public static readonly UInt64Formatter Instance; //Field offset: 0x0

	private static UInt64Formatter() { }

	private UInt64Formatter() { }

	public override ulong Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, ulong value, IFormatterResolver formatterResolver) { }

}

