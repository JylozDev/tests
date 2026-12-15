namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class NullableUInt64Formatter : IMessagePackFormatter<Nullable`1<UInt64>>, IMessagePackFormatter
{
	public static readonly NullableUInt64Formatter Instance; //Field offset: 0x0

	private static NullableUInt64Formatter() { }

	private NullableUInt64Formatter() { }

	public override Nullable<UInt64> Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Nullable<UInt64> value, IFormatterResolver formatterResolver) { }

}

