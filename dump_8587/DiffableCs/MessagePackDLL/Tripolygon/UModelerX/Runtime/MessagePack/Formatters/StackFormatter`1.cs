namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

public sealed class StackFormatter : CollectionFormatterBase<T, T[], Enumerator<T>, Stack`1<T>>
{

	public StackFormatter`1() { }

	protected virtual void Add(T[] collection, int index, T value) { }

	protected virtual Stack<T> Complete(T[] intermediateCollection) { }

	protected virtual T[] Create(int count) { }

	protected virtual Nullable<Int32> GetCount(Stack<T> sequence) { }

	protected virtual Enumerator<T> GetSourceEnumerator(Stack<T> source) { }

}

