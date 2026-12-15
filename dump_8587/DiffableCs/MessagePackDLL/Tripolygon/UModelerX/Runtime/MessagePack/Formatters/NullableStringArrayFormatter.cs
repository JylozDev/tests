namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class NullableStringArrayFormatter : IMessagePackFormatter<String[]>, IMessagePackFormatter
{
	public static readonly NullableStringArrayFormatter Instance; //Field offset: 0x0

	private static NullableStringArrayFormatter() { }

	private NullableStringArrayFormatter() { }

	public override String[] Deserialize(Byte[] bytes, int offset, IFormatterResolver typeResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, String[] value, IFormatterResolver typeResolver) { }

}

