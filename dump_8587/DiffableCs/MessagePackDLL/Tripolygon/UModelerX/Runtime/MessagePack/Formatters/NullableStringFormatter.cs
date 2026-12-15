namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class NullableStringFormatter : IMessagePackFormatter<String>, IMessagePackFormatter
{
	public static readonly NullableStringFormatter Instance; //Field offset: 0x0

	private static NullableStringFormatter() { }

	private NullableStringFormatter() { }

	public override string Deserialize(Byte[] bytes, int offset, IFormatterResolver typeResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, string value, IFormatterResolver typeResolver) { }

}

