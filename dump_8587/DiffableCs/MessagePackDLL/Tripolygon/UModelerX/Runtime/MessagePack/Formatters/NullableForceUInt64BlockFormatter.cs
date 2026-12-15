namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class NullableForceUInt64BlockFormatter : IMessagePackFormatter<Nullable`1<UInt64>>, IMessagePackFormatter
{
	public static readonly NullableForceUInt64BlockFormatter Instance; //Field offset: 0x0

	private static NullableForceUInt64BlockFormatter() { }

	private NullableForceUInt64BlockFormatter() { }

	public override Nullable<UInt64> Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Nullable<UInt64> value, IFormatterResolver formatterResolver) { }

}

