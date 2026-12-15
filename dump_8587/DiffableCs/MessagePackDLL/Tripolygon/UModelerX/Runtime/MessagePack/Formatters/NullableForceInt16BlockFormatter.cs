namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class NullableForceInt16BlockFormatter : IMessagePackFormatter<Nullable`1<Int16>>, IMessagePackFormatter
{
	public static readonly NullableForceInt16BlockFormatter Instance; //Field offset: 0x0

	private static NullableForceInt16BlockFormatter() { }

	private NullableForceInt16BlockFormatter() { }

	public override Nullable<Int16> Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Nullable<Int16> value, IFormatterResolver formatterResolver) { }

}

