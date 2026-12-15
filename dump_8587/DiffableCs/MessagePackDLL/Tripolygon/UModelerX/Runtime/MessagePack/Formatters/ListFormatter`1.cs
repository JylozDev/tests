namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class ListFormatter : IMessagePackFormatter<List`1<T>>, IMessagePackFormatter
{

	public ListFormatter`1() { }

	public override List<T> Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, List<T> value, IFormatterResolver formatterResolver) { }

}

