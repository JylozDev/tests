namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class UriFormatter : IMessagePackFormatter<Uri>, IMessagePackFormatter
{
	public static readonly IMessagePackFormatter<Uri> Instance; //Field offset: 0x0

	private static UriFormatter() { }

	private UriFormatter() { }

	public override Uri Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Uri value, IFormatterResolver formatterResolver) { }

}

