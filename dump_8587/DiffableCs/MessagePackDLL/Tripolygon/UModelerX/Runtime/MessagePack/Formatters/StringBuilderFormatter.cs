namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class StringBuilderFormatter : IMessagePackFormatter<StringBuilder>, IMessagePackFormatter
{
	public static readonly IMessagePackFormatter<StringBuilder> Instance; //Field offset: 0x0

	private static StringBuilderFormatter() { }

	private StringBuilderFormatter() { }

	public override StringBuilder Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, StringBuilder value, IFormatterResolver formatterResolver) { }

}

