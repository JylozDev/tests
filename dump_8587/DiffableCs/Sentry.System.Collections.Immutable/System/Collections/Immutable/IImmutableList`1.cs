namespace System.Collections.Immutable;

[NullableContext(1)]
internal interface IImmutableList : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>
{

	public IImmutableList<T> Add(T value) { }

	public IImmutableList<T> AddRange(IEnumerable<T> items) { }

	public IImmutableList<T> Clear() { }

	public int IndexOf(T item, int index, int count, IEqualityComparer<T> equalityComparer) { }

	public IImmutableList<T> Insert(int index, T element) { }

	public IImmutableList<T> InsertRange(int index, IEnumerable<T> items) { }

	public int LastIndexOf(T item, int index, int count, IEqualityComparer<T> equalityComparer) { }

	public IImmutableList<T> Remove(T value, IEqualityComparer<T> equalityComparer) { }

	public IImmutableList<T> RemoveAll(Predicate<T> match) { }

	public IImmutableList<T> RemoveAt(int index) { }

	public IImmutableList<T> RemoveRange(IEnumerable<T> items, IEqualityComparer<T> equalityComparer) { }

	public IImmutableList<T> RemoveRange(int index, int count) { }

	public IImmutableList<T> Replace(T oldValue, T newValue, IEqualityComparer<T> equalityComparer) { }

	public IImmutableList<T> SetItem(int index, T value) { }

}

