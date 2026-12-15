namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class NullableSingleFormatter : IMessagePackFormatter<Nullable`1<Single>>, IMessagePackFormatter
{
	public static readonly NullableSingleFormatter Instance; //Field offset: 0x0

	private static NullableSingleFormatter() { }

	private NullableSingleFormatter() { }

	public override Nullable<Single> Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Nullable<Single> value, IFormatterResolver formatterResolver) { }

}

