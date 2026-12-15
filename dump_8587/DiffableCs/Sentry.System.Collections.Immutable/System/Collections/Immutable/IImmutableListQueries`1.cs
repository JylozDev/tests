namespace System.Collections.Immutable;

[NullableContext(1)]
internal interface IImmutableListQueries : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>
{

	public int BinarySearch(int index, int count, T item, IComparer<T> comparer) { }

	public int BinarySearch(T item) { }

	public int BinarySearch(T item, IComparer<T> comparer) { }

	public ImmutableList<TOutput> ConvertAll(Func<T, TOutput> converter) { }

	public void CopyTo(T[] array, int arrayIndex) { }

	public void CopyTo(int index, T[] array, int arrayIndex, int count) { }

	public void CopyTo(T[] array) { }

	public bool Exists(Predicate<T> match) { }

	public T Find(Predicate<T> match) { }

	public ImmutableList<T> FindAll(Predicate<T> match) { }

	public int FindIndex(int startIndex, Predicate<T> match) { }

	public int FindIndex(int startIndex, int count, Predicate<T> match) { }

	public int FindIndex(Predicate<T> match) { }

	public T FindLast(Predicate<T> match) { }

	public int FindLastIndex(Predicate<T> match) { }

	public int FindLastIndex(int startIndex, Predicate<T> match) { }

	public int FindLastIndex(int startIndex, int count, Predicate<T> match) { }

	public void ForEach(Action<T> action) { }

	public ImmutableList<T> GetRange(int index, int count) { }

	public bool TrueForAll(Predicate<T> match) { }

}

