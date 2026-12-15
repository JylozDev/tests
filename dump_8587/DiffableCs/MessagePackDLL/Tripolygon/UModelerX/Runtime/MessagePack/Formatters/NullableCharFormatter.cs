namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class NullableCharFormatter : IMessagePackFormatter<Nullable`1<Char>>, IMessagePackFormatter
{
	public static readonly NullableCharFormatter Instance; //Field offset: 0x0

	private static NullableCharFormatter() { }

	private NullableCharFormatter() { }

	public override Nullable<Char> Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Nullable<Char> value, IFormatterResolver formatterResolver) { }

}

