namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class ForceInt16BlockFormatter : IMessagePackFormatter<Int16>, IMessagePackFormatter
{
	public static readonly ForceInt16BlockFormatter Instance; //Field offset: 0x0

	private static ForceInt16BlockFormatter() { }

	private ForceInt16BlockFormatter() { }

	public override short Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, short value, IFormatterResolver formatterResolver) { }

}

