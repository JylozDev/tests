namespace System.Collections.Immutable;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class ImmutableDictionary
{
	[CompilerGenerated]
	private sealed class <>c__12
	{
		public static readonly <>c__12<TSource, TKey> <>9; //Field offset: 0x0
		public static Func<TSource, TSource> <>9__12_0; //Field offset: 0x0

		private static <>c__12`2() { }

		public <>c__12`2() { }

		internal TSource <ToImmutableDictionary>b__12_0(TSource v) { }

	}

	[CompilerGenerated]
	private sealed class <>c__13
	{
		public static readonly <>c__13<TSource, TKey> <>9; //Field offset: 0x0
		public static Func<TSource, TSource> <>9__13_0; //Field offset: 0x0

		private static <>c__13`2() { }

		public <>c__13`2() { }

		internal TSource <ToImmutableDictionary>b__13_0(TSource v) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public Func<TSource, TKey> keySelector; //Field offset: 0x0
		public Func<TSource, TValue> elementSelector; //Field offset: 0x0

		public <>c__DisplayClass9_0`3() { }

		internal KeyValuePair<TKey, TValue> <ToImmutableDictionary>b__0(TSource element) { }

	}


	[Extension]
	public static bool Contains(IImmutableDictionary<TKey, TValue> map, TKey key, TValue value) { }

	public static ImmutableDictionary<TKey, TValue> Create() { }

	public static ImmutableDictionary<TKey, TValue> Create(IEqualityComparer<TKey> keyComparer) { }

	public static ImmutableDictionary<TKey, TValue> Create(IEqualityComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer) { }

	public static Builder<TKey, TValue> CreateBuilder() { }

	public static Builder<TKey, TValue> CreateBuilder(IEqualityComparer<TKey> keyComparer) { }

	public static Builder<TKey, TValue> CreateBuilder(IEqualityComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer) { }

	public static ImmutableDictionary<TKey, TValue> CreateRange(IEnumerable<KeyValuePair`2<TKey, TValue>> items) { }

	public static ImmutableDictionary<TKey, TValue> CreateRange(IEqualityComparer<TKey> keyComparer, IEnumerable<KeyValuePair`2<TKey, TValue>> items) { }

	public static ImmutableDictionary<TKey, TValue> CreateRange(IEqualityComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer, IEnumerable<KeyValuePair`2<TKey, TValue>> items) { }

	[Extension]
	public static TValue GetValueOrDefault(IImmutableDictionary<TKey, TValue> dictionary, TKey key, TValue defaultValue) { }

	[Extension]
	public static TValue GetValueOrDefault(IImmutableDictionary<TKey, TValue> dictionary, TKey key) { }

	[Extension]
	public static ImmutableDictionary<TKey, TValue> ToImmutableDictionary(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TValue> elementSelector, IEqualityComparer<TKey> keyComparer) { }

	[Extension]
	public static ImmutableDictionary<TKey, TSource> ToImmutableDictionary(IEnumerable<TSource> source, Func<TSource, TKey> keySelector) { }

	[Extension]
	public static ImmutableDictionary<TKey, TSource> ToImmutableDictionary(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IEqualityComparer<TKey> keyComparer) { }

	[Extension]
	public static ImmutableDictionary<TKey, TValue> ToImmutableDictionary(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TValue> elementSelector) { }

	[Extension]
	public static ImmutableDictionary<TKey, TValue> ToImmutableDictionary(IEnumerable<KeyValuePair`2<TKey, TValue>> source, IEqualityComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer) { }

	[Extension]
	public static ImmutableDictionary<TKey, TValue> ToImmutableDictionary(IEnumerable<KeyValuePair`2<TKey, TValue>> source, IEqualityComparer<TKey> keyComparer) { }

	[Extension]
	public static ImmutableDictionary<TKey, TValue> ToImmutableDictionary(IEnumerable<KeyValuePair`2<TKey, TValue>> source) { }

	[Extension]
	public static ImmutableDictionary<TKey, TValue> ToImmutableDictionary(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TValue> elementSelector, IEqualityComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer) { }

	[Extension]
	public static ImmutableDictionary<TKey, TValue> ToImmutableDictionary(Builder<TKey, TValue> builder) { }

}

