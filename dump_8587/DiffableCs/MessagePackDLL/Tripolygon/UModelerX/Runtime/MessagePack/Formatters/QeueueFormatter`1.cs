namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class QeueueFormatter : CollectionFormatterBase<T, Queue`1<T>, Enumerator<T>, Queue`1<T>>
{

	public QeueueFormatter`1() { }

	protected virtual void Add(Queue<T> collection, int index, T value) { }

	protected virtual Queue<T> Complete(Queue<T> intermediateCollection) { }

	protected virtual Queue<T> Create(int count) { }

	protected virtual Nullable<Int32> GetCount(Queue<T> sequence) { }

	protected virtual Enumerator<T> GetSourceEnumerator(Queue<T> source) { }

}

