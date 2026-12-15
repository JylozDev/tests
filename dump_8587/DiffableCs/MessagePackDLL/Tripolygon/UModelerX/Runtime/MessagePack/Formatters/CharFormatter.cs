namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class CharFormatter : IMessagePackFormatter<Char>, IMessagePackFormatter
{
	public static readonly CharFormatter Instance; //Field offset: 0x0

	private static CharFormatter() { }

	private CharFormatter() { }

	public override char Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, char value, IFormatterResolver formatterResolver) { }

}

