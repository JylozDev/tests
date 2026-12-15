namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class NullableInt32Formatter : IMessagePackFormatter<Nullable`1<Int32>>, IMessagePackFormatter
{
	public static readonly NullableInt32Formatter Instance; //Field offset: 0x0

	private static NullableInt32Formatter() { }

	private NullableInt32Formatter() { }

	public override Nullable<Int32> Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Nullable<Int32> value, IFormatterResolver formatterResolver) { }

}

