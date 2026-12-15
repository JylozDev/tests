namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class EnumAsStringFormatter : IMessagePackFormatter<T>, IMessagePackFormatter
{
	private readonly Dictionary<String, T> nameValueMapping; //Field offset: 0x0
	private readonly Dictionary<T, String> valueNameMapping; //Field offset: 0x0

	public EnumAsStringFormatter`1() { }

	public override T Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, T value, IFormatterResolver formatterResolver) { }

}

