namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class InterfaceCollectionFormatter : CollectionFormatterBase<T, T[], ICollection`1<T>>
{

	public InterfaceCollectionFormatter`1() { }

	protected virtual void Add(T[] collection, int index, T value) { }

	protected virtual ICollection<T> Complete(T[] intermediateCollection) { }

	protected virtual T[] Create(int count) { }

}

