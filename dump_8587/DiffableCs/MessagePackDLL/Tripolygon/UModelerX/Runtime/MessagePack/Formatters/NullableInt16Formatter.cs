namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class NullableInt16Formatter : IMessagePackFormatter<Nullable`1<Int16>>, IMessagePackFormatter
{
	public static readonly NullableInt16Formatter Instance; //Field offset: 0x0

	private static NullableInt16Formatter() { }

	private NullableInt16Formatter() { }

	public override Nullable<Int16> Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Nullable<Int16> value, IFormatterResolver formatterResolver) { }

}

