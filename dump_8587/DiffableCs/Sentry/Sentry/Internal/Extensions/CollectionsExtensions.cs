namespace Sentry.Internal.Extensions;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class CollectionsExtensions
{
	[CompilerGenerated]
	private sealed class <>c__0
	{
		[Nullable(0)]
		public static readonly <>c__0<TValue> <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public static Func<String, Object> <>9__0_0; //Field offset: 0x0

		private static <>c__0`1() { }

		public <>c__0`1() { }

		internal object <GetOrCreate>b__0_0(string _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__3
	{
		[Nullable(0)]
		public static readonly <>c__3<TKey, TValue> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<TKey, TValue>, TKey> <>9__3_0; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<TKey, TValue>, TValue> <>9__3_1; //Field offset: 0x0

		private static <>c__3`2() { }

		public <>c__3`2() { }

		[NullableContext(0)]
		internal TKey <ToDict>b__3_0(KeyValuePair<TKey, TValue> kvp) { }

		[NullableContext(0)]
		internal TValue <ToDict>b__3_1(KeyValuePair<TKey, TValue> kvp) { }

	}

	[CompilerGenerated]
	private sealed class <>c__8
	{
		[Nullable(0)]
		public static readonly <>c__8<T> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<T, Boolean> <>9__8_0; //Field offset: 0x0
		[Nullable(0)]
		public static Func<T, T> <>9__8_1; //Field offset: 0x0

		private static <>c__8`1() { }

		public <>c__8`1() { }

		[NullableContext(0)]
		internal bool <ExceptNulls>b__8_0(T x) { }

		[NullableContext(0)]
		internal T <ExceptNulls>b__8_1(T x) { }

	}

	[CompilerGenerated]
	private sealed class <WhereNotNullValue>d__4 : IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable, IEnumerator<KeyValuePair`2<TKey, TValue>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0})]
		private KeyValuePair<TKey, TValue> <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 2})]
		private IEnumerable<KeyValuePair`2<TKey, TValue>> source; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 2})]
		public IEnumerable<KeyValuePair`2<TKey, TValue>> <>3__source; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 2})]
		private IEnumerator<KeyValuePair`2<TKey, TValue>> <>7__wrap1; //Field offset: 0x0

		private override KeyValuePair<TKey, TValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 11
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 43
		}

		[DebuggerHidden]
		public <WhereNotNullValue>d__4`2(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<KeyValuePair`2<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }

		[DebuggerHidden]
		private override KeyValuePair<TKey, TValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_Current() { }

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
	public static IEnumerable<KeyValuePair`2<TKey, TValue>> Append(IEnumerable<KeyValuePair`2<TKey, TValue>> source, TKey key, TValue value) { }

	[Extension]
	public static IReadOnlyList<T> AsReadOnly(IList<T> list) { }

	[Extension]
	public static IReadOnlyDictionary<TKey, TValue> AsReadOnly(IDictionary<TKey, TValue> dictionary) { }

	[Extension]
	public static IEnumerable<T> ExceptNulls(IEnumerable<T> source) { }

	[Extension]
	public static TValue GetOrCreate(ConcurrentDictionary<String, Object> dictionary, string key) { }

	[Extension]
	internal static Dictionary<TKey, TValue> ToDict(IEnumerable<KeyValuePair`2<TKey, TValue>> source) { }

	[Extension]
	public static void TryCopyTo(IDictionary<TKey, TValue> from, IDictionary<TKey, TValue> to) { }

	[Extension]
	public static bool TryGetTypedValue(IDictionary<String, Object> source, string key, out T value) { }

	[Extension]
	public static TValue TryGetValue(ConcurrentDictionary<String, Object> dictionary, string key) { }

	[Extension]
	[IteratorStateMachine(typeof(<WhereNotNullValue>d__4`2))]
	public static IEnumerable<KeyValuePair`2<TKey, TValue>> WhereNotNullValue(IEnumerable<KeyValuePair`2<TKey, TValue>> source) { }

}

