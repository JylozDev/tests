namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public abstract class CollectionFormatterBase : CollectionFormatterBase<TElement, TCollection, TCollection>
{

	protected CollectionFormatterBase`2() { }

	protected virtual TCollection Complete(TCollection intermediateCollection) { }

}

