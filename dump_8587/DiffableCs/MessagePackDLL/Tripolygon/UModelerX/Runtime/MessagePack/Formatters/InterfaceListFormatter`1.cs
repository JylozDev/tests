namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class InterfaceListFormatter : CollectionFormatterBase<T, T[], IList`1<T>>
{

	public InterfaceListFormatter`1() { }

	protected virtual void Add(T[] collection, int index, T value) { }

	protected virtual IList<T> Complete(T[] intermediateCollection) { }

	protected virtual T[] Create(int count) { }

}

