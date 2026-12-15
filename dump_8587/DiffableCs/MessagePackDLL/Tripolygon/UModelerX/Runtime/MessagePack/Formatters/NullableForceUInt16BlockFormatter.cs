namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class NullableForceUInt16BlockFormatter : IMessagePackFormatter<Nullable`1<UInt16>>, IMessagePackFormatter
{
	public static readonly NullableForceUInt16BlockFormatter Instance; //Field offset: 0x0

	private static NullableForceUInt16BlockFormatter() { }

	private NullableForceUInt16BlockFormatter() { }

	public override Nullable<UInt16> Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Nullable<UInt16> value, IFormatterResolver formatterResolver) { }

}

