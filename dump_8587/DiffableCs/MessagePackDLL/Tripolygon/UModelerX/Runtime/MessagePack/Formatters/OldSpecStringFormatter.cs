namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class OldSpecStringFormatter : IMessagePackFormatter<String>, IMessagePackFormatter
{
	public static readonly OldSpecStringFormatter Instance; //Field offset: 0x0

	private static OldSpecStringFormatter() { }

	public OldSpecStringFormatter() { }

	public override string Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, string value, IFormatterResolver formatterResolver) { }

}

