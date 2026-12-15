namespace System.Collections.Immutable;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class ImmutableHashSet
{

	public static ImmutableHashSet<T> Create() { }

	public static ImmutableHashSet<T> Create(IEqualityComparer<T> equalityComparer) { }

	public static ImmutableHashSet<T> Create(T item) { }

	public static ImmutableHashSet<T> Create(IEqualityComparer<T> equalityComparer, T item) { }

	public static ImmutableHashSet<T> Create(T[] items) { }

	public static ImmutableHashSet<T> Create(IEqualityComparer<T> equalityComparer, T[] items) { }

	public static Builder<T> CreateBuilder() { }

	public static Builder<T> CreateBuilder(IEqualityComparer<T> equalityComparer) { }

	public static ImmutableHashSet<T> CreateRange(IEnumerable<T> items) { }

	public static ImmutableHashSet<T> CreateRange(IEqualityComparer<T> equalityComparer, IEnumerable<T> items) { }

	[Extension]
	public static ImmutableHashSet<TSource> ToImmutableHashSet(IEnumerable<TSource> source, IEqualityComparer<TSource> equalityComparer) { }

	[Extension]
	public static ImmutableHashSet<TSource> ToImmutableHashSet(Builder<TSource> builder) { }

	[Extension]
	public static ImmutableHashSet<TSource> ToImmutableHashSet(IEnumerable<TSource> source) { }

}

