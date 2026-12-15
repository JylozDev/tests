namespace System.Collections.Immutable;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class ImmutableArray
{
	internal static readonly Byte[] TwoElementArray; //Field offset: 0x0

	private static ImmutableArray() { }

	[Extension]
	public static int BinarySearch(ImmutableArray<T> array, int index, int length, T value) { }

	[Extension]
	public static int BinarySearch(ImmutableArray<T> array, T value, IComparer<T> comparer) { }

	[Extension]
	public static int BinarySearch(ImmutableArray<T> array, T value) { }

	[Extension]
	public static int BinarySearch(ImmutableArray<T> array, int index, int length, T value, IComparer<T> comparer) { }

	[NullableContext(2)]
	public static ImmutableArray<T> Create(ImmutableArray<T> items, int start, int length) { }

	public static ImmutableArray<T> Create(T[] items, int start, int length) { }

	[NullableContext(2)]
	public static ImmutableArray<T> Create() { }

	public static ImmutableArray<T> Create(T item1, T item2, T item3, T item4) { }

	public static ImmutableArray<T> Create(T item1, T item2, T item3) { }

	public static ImmutableArray<T> Create(T item1, T item2) { }

	public static ImmutableArray<T> Create(T item) { }

	[NullableContext(2)]
	public static ImmutableArray<T> Create(T[] items) { }

	public static Builder<T> CreateBuilder() { }

	public static Builder<T> CreateBuilder(int initialCapacity) { }

	public static ImmutableArray<T> CreateRange(IEnumerable<T> items) { }

	[NullableContext(2)]
	public static ImmutableArray<TResult> CreateRange(ImmutableArray<TSource> items, Func<TSource, TResult> selector) { }

	[NullableContext(2)]
	public static ImmutableArray<TResult> CreateRange(ImmutableArray<TSource> items, Func<TSource, TArg, TResult> selector, TArg arg) { }

	[NullableContext(2)]
	public static ImmutableArray<TResult> CreateRange(ImmutableArray<TSource> items, int start, int length, Func<TSource, TArg, TResult> selector, TArg arg) { }

	[NullableContext(2)]
	public static ImmutableArray<TResult> CreateRange(ImmutableArray<TSource> items, int start, int length, Func<TSource, TResult> selector) { }

	[Extension]
	public static ImmutableArray<TSource> ToImmutableArray(IEnumerable<TSource> items) { }

	[Extension]
	public static ImmutableArray<TSource> ToImmutableArray(Builder<TSource> builder) { }

}

