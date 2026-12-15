namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class NullableUInt32Formatter : IMessagePackFormatter<Nullable`1<UInt32>>, IMessagePackFormatter
{
	public static readonly NullableUInt32Formatter Instance; //Field offset: 0x0

	private static NullableUInt32Formatter() { }

	private NullableUInt32Formatter() { }

	public override Nullable<UInt32> Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Nullable<UInt32> value, IFormatterResolver formatterResolver) { }

}

