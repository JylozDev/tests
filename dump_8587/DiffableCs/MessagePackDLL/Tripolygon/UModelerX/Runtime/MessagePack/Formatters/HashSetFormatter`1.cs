namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class HashSetFormatter : CollectionFormatterBase<T, HashSet`1<T>, Enumerator<T>, HashSet`1<T>>
{

	public HashSetFormatter`1() { }

	protected virtual void Add(HashSet<T> collection, int index, T value) { }

	protected virtual HashSet<T> Complete(HashSet<T> intermediateCollection) { }

	protected virtual HashSet<T> Create(int count) { }

	protected virtual Nullable<Int32> GetCount(HashSet<T> sequence) { }

	protected virtual Enumerator<T> GetSourceEnumerator(HashSet<T> source) { }

}

