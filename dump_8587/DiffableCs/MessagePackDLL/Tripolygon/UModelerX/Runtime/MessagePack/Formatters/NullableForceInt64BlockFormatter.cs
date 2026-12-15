namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class NullableForceInt64BlockFormatter : IMessagePackFormatter<Nullable`1<Int64>>, IMessagePackFormatter
{
	public static readonly NullableForceInt64BlockFormatter Instance; //Field offset: 0x0

	private static NullableForceInt64BlockFormatter() { }

	private NullableForceInt64BlockFormatter() { }

	public override Nullable<Int64> Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Nullable<Int64> value, IFormatterResolver formatterResolver) { }

}

