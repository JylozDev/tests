namespace System.Collections.Immutable;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class ImmutableSortedSet
{

	public static ImmutableSortedSet<T> Create() { }

	public static ImmutableSortedSet<T> Create(IComparer<T> comparer) { }

	public static ImmutableSortedSet<T> Create(T item) { }

	public static ImmutableSortedSet<T> Create(IComparer<T> comparer, T item) { }

	public static ImmutableSortedSet<T> Create(T[] items) { }

	public static ImmutableSortedSet<T> Create(IComparer<T> comparer, T[] items) { }

	public static Builder<T> CreateBuilder() { }

	public static Builder<T> CreateBuilder(IComparer<T> comparer) { }

	public static ImmutableSortedSet<T> CreateRange(IEnumerable<T> items) { }

	public static ImmutableSortedSet<T> CreateRange(IComparer<T> comparer, IEnumerable<T> items) { }

	[Extension]
	public static ImmutableSortedSet<TSource> ToImmutableSortedSet(IEnumerable<TSource> source, IComparer<TSource> comparer) { }

	[Extension]
	public static ImmutableSortedSet<TSource> ToImmutableSortedSet(IEnumerable<TSource> source) { }

	[Extension]
	public static ImmutableSortedSet<TSource> ToImmutableSortedSet(Builder<TSource> builder) { }

}

