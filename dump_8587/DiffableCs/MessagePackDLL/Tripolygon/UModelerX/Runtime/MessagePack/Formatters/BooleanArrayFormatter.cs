namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class BooleanArrayFormatter : IMessagePackFormatter<Boolean[]>, IMessagePackFormatter
{
	public static readonly BooleanArrayFormatter Instance; //Field offset: 0x0

	private static BooleanArrayFormatter() { }

	private BooleanArrayFormatter() { }

	public override Boolean[] Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, Boolean[] value, IFormatterResolver formatterResolver) { }

}

