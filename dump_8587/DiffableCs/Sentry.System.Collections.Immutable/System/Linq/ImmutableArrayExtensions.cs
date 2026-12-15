namespace System.Linq;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class ImmutableArrayExtensions
{
	[CompilerGenerated]
	private sealed class <SelectManyIterator>d__36 : IEnumerable<TResult>, IEnumerable, IEnumerator<TResult>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private TResult <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private ImmutableArray<TSource> immutableArray; //Field offset: 0x0
		public ImmutableArray<TSource> <>3__immutableArray; //Field offset: 0x0
		private Func<TSource, IEnumerable`1<TCollection>> collectionSelector; //Field offset: 0x0
		public Func<TSource, IEnumerable`1<TCollection>> <>3__collectionSelector; //Field offset: 0x0
		private Func<TSource, TCollection, TResult> resultSelector; //Field offset: 0x0
		public Func<TSource, TCollection, TResult> <>3__resultSelector; //Field offset: 0x0
		private TSource[] <>7__wrap1; //Field offset: 0x0
		private int <>7__wrap2; //Field offset: 0x0
		private TSource <item>5__4; //Field offset: 0x0
		private IEnumerator<TCollection> <>7__wrap4; //Field offset: 0x0

		private override TResult System.Collections.Generic.IEnumerator<TResult>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 172
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 173
		}

		[DebuggerHidden]
		public <SelectManyIterator>d__36`3(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<TResult> System.Collections.Generic.IEnumerable<TResult>.GetEnumerator() { }

		[DebuggerHidden]
		private override TResult System.Collections.Generic.IEnumerator<TResult>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}


	[Extension]
	public static TAccumulate Aggregate(ImmutableArray<T> immutableArray, TAccumulate seed, Func<TAccumulate, T, TAccumulate> func) { }

	[Extension]
	[NullableContext(2)]
	public static T Aggregate(ImmutableArray<T> immutableArray, Func<T, T, T> func) { }

	[Extension]
	public static TResult Aggregate(ImmutableArray<T> immutableArray, TAccumulate seed, Func<TAccumulate, T, TAccumulate> func, Func<TAccumulate, TResult> resultSelector) { }

	[Extension]
	public static bool All(ImmutableArray<T> immutableArray, Func<T, Boolean> predicate) { }

	[Extension]
	public static bool Any(Builder<T> builder) { }

	[Extension]
	[NullableContext(2)]
	public static bool Any(ImmutableArray<T> immutableArray) { }

	[Extension]
	public static bool Any(ImmutableArray<T> immutableArray, Func<T, Boolean> predicate) { }

	[Extension]
	public static T ElementAt(ImmutableArray<T> immutableArray, int index) { }

	[Extension]
	[NullableContext(2)]
	public static T ElementAtOrDefault(ImmutableArray<T> immutableArray, int index) { }

	[Extension]
	public static T First(Builder<T> builder) { }

	[Extension]
	public static T First(ImmutableArray<T> immutableArray) { }

	[Extension]
	public static T First(ImmutableArray<T> immutableArray, Func<T, Boolean> predicate) { }

	[Extension]
	[NullableContext(2)]
	public static T FirstOrDefault(ImmutableArray<T> immutableArray, Func<T, Boolean> predicate) { }

	[Extension]
	[NullableContext(2)]
	public static T FirstOrDefault(Builder<T> builder) { }

	[Extension]
	[NullableContext(2)]
	public static T FirstOrDefault(ImmutableArray<T> immutableArray) { }

	[Extension]
	public static T Last(ImmutableArray<T> immutableArray) { }

	[Extension]
	public static T Last(Builder<T> builder) { }

	[Extension]
	public static T Last(ImmutableArray<T> immutableArray, Func<T, Boolean> predicate) { }

	[Extension]
	[NullableContext(2)]
	public static T LastOrDefault(ImmutableArray<T> immutableArray, Func<T, Boolean> predicate) { }

	[Extension]
	[NullableContext(2)]
	public static T LastOrDefault(Builder<T> builder) { }

	[Extension]
	[NullableContext(2)]
	public static T LastOrDefault(ImmutableArray<T> immutableArray) { }

	[Extension]
	public static IEnumerable<TResult> Select(ImmutableArray<T> immutableArray, Func<T, TResult> selector) { }

	[Extension]
	public static IEnumerable<TResult> SelectMany(ImmutableArray<TSource> immutableArray, Func<TSource, IEnumerable`1<TCollection>> collectionSelector, Func<TSource, TCollection, TResult> resultSelector) { }

	[Extension]
	[IteratorStateMachine(typeof(<SelectManyIterator>d__36`3))]
	private static IEnumerable<TResult> SelectManyIterator(ImmutableArray<TSource> immutableArray, Func<TSource, IEnumerable`1<TCollection>> collectionSelector, Func<TSource, TCollection, TResult> resultSelector) { }

	[Extension]
	public static bool SequenceEqual(ImmutableArray<TBase> immutableArray, IEnumerable<TDerived> items, IEqualityComparer<TBase> comparer = null) { }

	[Extension]
	[NullableContext(0)]
	public static bool SequenceEqual(ImmutableArray<TBase> immutableArray, ImmutableArray<TDerived> items, IEqualityComparer<TBase> comparer = null) { }

	[Extension]
	public static bool SequenceEqual(ImmutableArray<TBase> immutableArray, ImmutableArray<TDerived> items, Func<TBase, TBase, Boolean> predicate) { }

	[Extension]
	public static T Single(ImmutableArray<T> immutableArray) { }

	[Extension]
	public static T Single(ImmutableArray<T> immutableArray, Func<T, Boolean> predicate) { }

	[Extension]
	[NullableContext(2)]
	public static T SingleOrDefault(ImmutableArray<T> immutableArray) { }

	[Extension]
	[NullableContext(2)]
	public static T SingleOrDefault(ImmutableArray<T> immutableArray, Func<T, Boolean> predicate) { }

	[Extension]
	public static T[] ToArray(ImmutableArray<T> immutableArray) { }

	[Extension]
	public static Dictionary<TKey, T> ToDictionary(ImmutableArray<T> immutableArray, Func<T, TKey> keySelector) { }

	[Extension]
	public static Dictionary<TKey, TElement> ToDictionary(ImmutableArray<T> immutableArray, Func<T, TKey> keySelector, Func<T, TElement> elementSelector) { }

	[Extension]
	public static Dictionary<TKey, T> ToDictionary(ImmutableArray<T> immutableArray, Func<T, TKey> keySelector, IEqualityComparer<TKey> comparer) { }

	[Extension]
	public static Dictionary<TKey, TElement> ToDictionary(ImmutableArray<T> immutableArray, Func<T, TKey> keySelector, Func<T, TElement> elementSelector, IEqualityComparer<TKey> comparer) { }

	[Extension]
	public static IEnumerable<T> Where(ImmutableArray<T> immutableArray, Func<T, Boolean> predicate) { }

}

