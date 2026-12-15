namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class InterfaceEnumerableFormatter : CollectionFormatterBase<T, T[], IEnumerable`1<T>>
{

	public InterfaceEnumerableFormatter`1() { }

	protected virtual void Add(T[] collection, int index, T value) { }

	protected virtual IEnumerable<T> Complete(T[] intermediateCollection) { }

	protected virtual T[] Create(int count) { }

}

