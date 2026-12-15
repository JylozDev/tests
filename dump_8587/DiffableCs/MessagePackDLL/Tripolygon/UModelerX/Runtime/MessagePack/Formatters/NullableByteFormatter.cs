namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class NullableByteFormatter : IMessagePackFormatter<Nullable`1<Byte>>, IMessagePackFormatter
{
	public static readonly NullableByteFormatter Instance; //Field offset: 0x0

	private static NullableByteFormatter() { }

	private NullableByteFormatter() { }

	public override Nullable<Byte> Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Nullable<Byte> value, IFormatterResolver formatterResolver) { }

}

