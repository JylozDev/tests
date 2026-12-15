namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class NullableForceInt32BlockFormatter : IMessagePackFormatter<Nullable`1<Int32>>, IMessagePackFormatter
{
	public static readonly NullableForceInt32BlockFormatter Instance; //Field offset: 0x0

	private static NullableForceInt32BlockFormatter() { }

	private NullableForceInt32BlockFormatter() { }

	public override Nullable<Int32> Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Nullable<Int32> value, IFormatterResolver formatterResolver) { }

}

