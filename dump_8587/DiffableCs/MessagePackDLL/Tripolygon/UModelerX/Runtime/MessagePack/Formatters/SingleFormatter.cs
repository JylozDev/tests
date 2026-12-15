namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class SingleFormatter : IMessagePackFormatter<Single>, IMessagePackFormatter
{
	public static readonly SingleFormatter Instance; //Field offset: 0x0

	private static SingleFormatter() { }

	private SingleFormatter() { }

	public override float Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, float value, IFormatterResolver formatterResolver) { }

}

