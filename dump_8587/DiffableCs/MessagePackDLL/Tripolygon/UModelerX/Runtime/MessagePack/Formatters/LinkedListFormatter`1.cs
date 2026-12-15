namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class LinkedListFormatter : CollectionFormatterBase<T, LinkedList`1<T>, Enumerator<T>, LinkedList`1<T>>
{

	public LinkedListFormatter`1() { }

	protected virtual void Add(LinkedList<T> collection, int index, T value) { }

	protected virtual LinkedList<T> Complete(LinkedList<T> intermediateCollection) { }

	protected virtual LinkedList<T> Create(int count) { }

	protected virtual Enumerator<T> GetSourceEnumerator(LinkedList<T> source) { }

}

