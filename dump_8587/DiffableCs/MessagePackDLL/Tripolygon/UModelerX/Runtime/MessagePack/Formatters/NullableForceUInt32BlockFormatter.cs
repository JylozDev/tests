namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class NullableForceUInt32BlockFormatter : IMessagePackFormatter<Nullable`1<UInt32>>, IMessagePackFormatter
{
	public static readonly NullableForceUInt32BlockFormatter Instance; //Field offset: 0x0

	private static NullableForceUInt32BlockFormatter() { }

	private NullableForceUInt32BlockFormatter() { }

	public override Nullable<UInt32> Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Nullable<UInt32> value, IFormatterResolver formatterResolver) { }

}

