namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class NullableForceSByteBlockFormatter : IMessagePackFormatter<Nullable`1<SByte>>, IMessagePackFormatter
{
	public static readonly NullableForceSByteBlockFormatter Instance; //Field offset: 0x0

	private static NullableForceSByteBlockFormatter() { }

	private NullableForceSByteBlockFormatter() { }

	public override Nullable<SByte> Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Nullable<SByte> value, IFormatterResolver formatterResolver) { }

}

