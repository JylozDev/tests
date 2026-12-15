namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class ArraySegmentFormatter : IMessagePackFormatter<ArraySegment`1<T>>, IMessagePackFormatter
{

	public ArraySegmentFormatter`1() { }

	public override ArraySegment<T> Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, ArraySegment<T> value, IFormatterResolver formatterResolver) { }

}

