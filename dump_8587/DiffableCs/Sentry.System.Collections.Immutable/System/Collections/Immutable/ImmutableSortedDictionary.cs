namespace System.Collections.Immutable;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class ImmutableSortedDictionary
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public Func<TSource, TKey> keySelector; //Field offset: 0x0
		public Func<TSource, TValue> elementSelector; //Field offset: 0x0

		public <>c__DisplayClass9_0`3() { }

		internal KeyValuePair<TKey, TValue> <ToImmutableSortedDictionary>b__0(TSource element) { }

	}


	public static ImmutableSortedDictionary<TKey, TValue> Create() { }

	public static ImmutableSortedDictionary<TKey, TValue> Create(IComparer<TKey> keyComparer) { }

	public static ImmutableSortedDictionary<TKey, TValue> Create(IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer) { }

	public static Builder<TKey, TValue> CreateBuilder() { }

	public static Builder<TKey, TValue> CreateBuilder(IComparer<TKey> keyComparer) { }

	public static Builder<TKey, TValue> CreateBuilder(IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer) { }

	public static ImmutableSortedDictionary<TKey, TValue> CreateRange(IEnumerable<KeyValuePair`2<TKey, TValue>> items) { }

	public static ImmutableSortedDictionary<TKey, TValue> CreateRange(IComparer<TKey> keyComparer, IEnumerable<KeyValuePair`2<TKey, TValue>> items) { }

	public static ImmutableSortedDictionary<TKey, TValue> CreateRange(IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer, IEnumerable<KeyValuePair`2<TKey, TValue>> items) { }

	[Extension]
	public static ImmutableSortedDictionary<TKey, TValue> ToImmutableSortedDictionary(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TValue> elementSelector, IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer) { }

	[Extension]
	public static ImmutableSortedDictionary<TKey, TValue> ToImmutableSortedDictionary(Builder<TKey, TValue> builder) { }

	[Extension]
	public static ImmutableSortedDictionary<TKey, TValue> ToImmutableSortedDictionary(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TValue> elementSelector, IComparer<TKey> keyComparer) { }

	[Extension]
	public static ImmutableSortedDictionary<TKey, TValue> ToImmutableSortedDictionary(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TValue> elementSelector) { }

	[Extension]
	public static ImmutableSortedDictionary<TKey, TValue> ToImmutableSortedDictionary(IEnumerable<KeyValuePair`2<TKey, TValue>> source, IComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer) { }

	[Extension]
	public static ImmutableSortedDictionary<TKey, TValue> ToImmutableSortedDictionary(IEnumerable<KeyValuePair`2<TKey, TValue>> source, IComparer<TKey> keyComparer) { }

	[Extension]
	public static ImmutableSortedDictionary<TKey, TValue> ToImmutableSortedDictionary(IEnumerable<KeyValuePair`2<TKey, TValue>> source) { }

}

