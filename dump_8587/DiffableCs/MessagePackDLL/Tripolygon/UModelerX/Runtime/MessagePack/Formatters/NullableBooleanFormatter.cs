namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class NullableBooleanFormatter : IMessagePackFormatter<Nullable`1<Boolean>>, IMessagePackFormatter
{
	public static readonly NullableBooleanFormatter Instance; //Field offset: 0x0

	private static NullableBooleanFormatter() { }

	private NullableBooleanFormatter() { }

	public override Nullable<Boolean> Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Nullable<Boolean> value, IFormatterResolver formatterResolver) { }

}

