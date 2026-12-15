namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class ThreeDimentionalArrayFormatter : IMessagePackFormatter<T[3]>, IMessagePackFormatter
{
	private const int ArrayLength = 4; //Field offset: 0x0

	public ThreeDimentionalArrayFormatter`1() { }

	public override T[3] Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, T[3] value, IFormatterResolver formatterResolver) { }

}

