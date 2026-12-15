namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class FourDimentionalArrayFormatter : IMessagePackFormatter<T[4]>, IMessagePackFormatter
{
	private const int ArrayLength = 5; //Field offset: 0x0

	public FourDimentionalArrayFormatter`1() { }

	public override T[4] Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, T[4] value, IFormatterResolver formatterResolver) { }

}

