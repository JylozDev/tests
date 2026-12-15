namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public abstract class CollectionFormatterBase : IMessagePackFormatter<TCollection>, IMessagePackFormatter
{

	protected CollectionFormatterBase`4() { }

	protected abstract void Add(TIntermediate collection, int index, TElement value) { }

	protected abstract TCollection Complete(TIntermediate intermediateCollection) { }

	protected abstract TIntermediate Create(int count) { }

	public override TCollection Deserialize(Byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize) { }

	protected override Nullable<Int32> GetCount(TCollection sequence) { }

	protected abstract TEnumerator GetSourceEnumerator(TCollection source) { }

	public override int Serialize(ref Byte[] bytes, int offset, TCollection value, IFormatterResolver formatterResolver) { }

}

