namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class OldSpecBinaryFormatter : IMessagePackFormatter<Byte[]>, IMessagePackFormatter
{
	public static readonly OldSpecBinaryFormatter Instance; //Field offset: 0x0

	private static OldSpecBinaryFormatter() { }

	public OldSpecBinaryFormatter() { }

	public override Byte[] Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Byte[] value, IFormatterResolver formatterResolver) { }

}

