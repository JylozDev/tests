namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class GuidFormatter : IMessagePackFormatter<Guid>, IMessagePackFormatter
{
	public static readonly IMessagePackFormatter<Guid> Instance; //Field offset: 0x0

	private static GuidFormatter() { }

	private GuidFormatter() { }

	public override Guid Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Guid value, IFormatterResolver formatterResolver) { }

}

