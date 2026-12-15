namespace System.Collections.Generic.Enumerable;

internal interface IEnumerableIList : IEnumerable<T>, IEnumerable
{

	public EnumeratorIList<T> GetEnumerator() { }

}

