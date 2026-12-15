namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class NullableInt64Formatter : IMessagePackFormatter<Nullable`1<Int64>>, IMessagePackFormatter
{
	public static readonly NullableInt64Formatter Instance; //Field offset: 0x0

	private static NullableInt64Formatter() { }

	private NullableInt64Formatter() { }

	public override Nullable<Int64> Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Nullable<Int64> value, IFormatterResolver formatterResolver) { }

}

