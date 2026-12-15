namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class ReadOnlyCollectionFormatter : CollectionFormatterBase<T, T[], ReadOnlyCollection`1<T>>
{

	public ReadOnlyCollectionFormatter`1() { }

	protected virtual void Add(T[] collection, int index, T value) { }

	protected virtual ReadOnlyCollection<T> Complete(T[] intermediateCollection) { }

	protected virtual T[] Create(int count) { }

}

