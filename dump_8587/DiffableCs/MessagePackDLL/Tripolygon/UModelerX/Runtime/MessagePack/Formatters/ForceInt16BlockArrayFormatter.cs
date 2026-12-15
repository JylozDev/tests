namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class ForceInt16BlockArrayFormatter : IMessagePackFormatter<Int16[]>, IMessagePackFormatter
{
	public static readonly ForceInt16BlockArrayFormatter Instance; //Field offset: 0x0

	private static ForceInt16BlockArrayFormatter() { }

	private ForceInt16BlockArrayFormatter() { }

	public override Int16[] Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Int16[] value, IFormatterResolver formatterResolver) { }

}

