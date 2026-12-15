namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class NullableForceByteBlockFormatter : IMessagePackFormatter<Nullable`1<Byte>>, IMessagePackFormatter
{
	public static readonly NullableForceByteBlockFormatter Instance; //Field offset: 0x0

	private static NullableForceByteBlockFormatter() { }

	private NullableForceByteBlockFormatter() { }

	public override Nullable<Byte> Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Nullable<Byte> value, IFormatterResolver formatterResolver) { }

}

