namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class InterfaceGroupingFormatter : IMessagePackFormatter<IGrouping`2<TKey, TElement>>, IMessagePackFormatter
{

	public InterfaceGroupingFormatter`2() { }

	public override IGrouping<TKey, TElement> Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	public override int Serialize(ref Byte[] bytes, int offset, IGrouping<TKey, TElement> value, IFormatterResolver formatterResolver) { }

}

