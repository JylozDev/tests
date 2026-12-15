namespace System.Collections.Immutable;

[NullableContext(1)]
internal interface IImmutableSet : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
{

	public IImmutableSet<T> Add(T value) { }

	public IImmutableSet<T> Clear() { }

	public bool Contains(T value) { }

	public IImmutableSet<T> Except(IEnumerable<T> other) { }

	public IImmutableSet<T> Intersect(IEnumerable<T> other) { }

	public bool IsProperSubsetOf(IEnumerable<T> other) { }

	public bool IsProperSupersetOf(IEnumerable<T> other) { }

	public bool IsSubsetOf(IEnumerable<T> other) { }

	public bool IsSupersetOf(IEnumerable<T> other) { }

	public bool Overlaps(IEnumerable<T> other) { }

	public IImmutableSet<T> Remove(T value) { }

	public bool SetEquals(IEnumerable<T> other) { }

	public IImmutableSet<T> SymmetricExcept(IEnumerable<T> other) { }

	public bool TryGetValue(T equalValue, out T actualValue) { }

	public IImmutableSet<T> Union(IEnumerable<T> other) { }

}

