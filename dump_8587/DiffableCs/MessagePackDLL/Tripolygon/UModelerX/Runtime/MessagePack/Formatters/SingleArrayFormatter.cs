namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class SingleArrayFormatter : IMessagePackFormatter<Single[]>, IMessagePackFormatter
{
	public static readonly SingleArrayFormatter Instance; //Field offset: 0x0

	private static SingleArrayFormatter() { }

	private SingleArrayFormatter() { }

	public override Single[] Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Single[] value, IFormatterResolver formatterResolver) { }

}

