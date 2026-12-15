namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class NullableUInt16Formatter : IMessagePackFormatter<Nullable`1<UInt16>>, IMessagePackFormatter
{
	public static readonly NullableUInt16Formatter Instance; //Field offset: 0x0

	private static NullableUInt16Formatter() { }

	private NullableUInt16Formatter() { }

	public override Nullable<UInt16> Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Nullable<UInt16> value, IFormatterResolver formatterResolver) { }

}

