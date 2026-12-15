namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class BooleanFormatter : IMessagePackFormatter<Boolean>, IMessagePackFormatter
{
	public static readonly BooleanFormatter Instance; //Field offset: 0x0

	private static BooleanFormatter() { }

	private BooleanFormatter() { }

	public override bool Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, bool value, IFormatterResolver formatterResolver) { }

}

