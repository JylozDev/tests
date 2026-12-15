namespace System.Collections.Immutable;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class ImmutableList
{

	public static ImmutableList<T> Create() { }

	public static ImmutableList<T> Create(T item) { }

	public static ImmutableList<T> Create(T[] items) { }

	public static Builder<T> CreateBuilder() { }

	public static ImmutableList<T> CreateRange(IEnumerable<T> items) { }

	[Extension]
	public static int IndexOf(IImmutableList<T> list, T item, int startIndex, int count) { }

	[Extension]
	public static int IndexOf(IImmutableList<T> list, T item, int startIndex) { }

	[Extension]
	public static int IndexOf(IImmutableList<T> list, T item, IEqualityComparer<T> equalityComparer) { }

	[Extension]
	public static int IndexOf(IImmutableList<T> list, T item) { }

	[Extension]
	public static int LastIndexOf(IImmutableList<T> list, T item, IEqualityComparer<T> equalityComparer) { }

	[Extension]
	public static int LastIndexOf(IImmutableList<T> list, T item) { }

	[Extension]
	public static int LastIndexOf(IImmutableList<T> list, T item, int startIndex, int count) { }

	[Extension]
	public static int LastIndexOf(IImmutableList<T> list, T item, int startIndex) { }

	[Extension]
	public static IImmutableList<T> Remove(IImmutableList<T> list, T value) { }

	[Extension]
	public static IImmutableList<T> RemoveRange(IImmutableList<T> list, IEnumerable<T> items) { }

	[Extension]
	public static IImmutableList<T> Replace(IImmutableList<T> list, T oldValue, T newValue) { }

	[Extension]
	public static ImmutableList<TSource> ToImmutableList(Builder<TSource> builder) { }

	[Extension]
	public static ImmutableList<TSource> ToImmutableList(IEnumerable<TSource> source) { }

}

