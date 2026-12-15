namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public abstract class CollectionFormatterBase : CollectionFormatterBase<TElement, TIntermediate, IEnumerator`1<TElement>, TCollection>
{

	protected CollectionFormatterBase`3() { }

	protected virtual IEnumerator<TElement> GetSourceEnumerator(TCollection source) { }

}

