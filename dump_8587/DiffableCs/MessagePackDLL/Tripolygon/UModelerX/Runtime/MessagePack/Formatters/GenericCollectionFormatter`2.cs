namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class GenericCollectionFormatter : CollectionFormatterBase<TElement, TCollection>
{

	public GenericCollectionFormatter`2() { }

	protected virtual void Add(TCollection collection, int index, TElement value) { }

	protected virtual TCollection Create(int count) { }

}

