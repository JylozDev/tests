namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class ForceInt32BlockArrayFormatter : IMessagePackFormatter<Int32[]>, IMessagePackFormatter
{
	public static readonly ForceInt32BlockArrayFormatter Instance; //Field offset: 0x0

	private static ForceInt32BlockArrayFormatter() { }

	private ForceInt32BlockArrayFormatter() { }

	public override Int32[] Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Int32[] value, IFormatterResolver formatterResolver) { }

}

