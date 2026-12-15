namespace System.Reflection.Internal;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class EnumerableExtensions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public Comparison<T> comparison; //Field offset: 0x0
		public List<T> source; //Field offset: 0x0

		public <>c__DisplayClass3_0`1() { }

		internal int <OrderBy>b__0(int left, int right) { }

	}

	[CompilerGenerated]
	private sealed class <OrderBy>d__3 : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private T <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private Comparison<T> comparison; //Field offset: 0x0
		public Comparison<T> <>3__comparison; //Field offset: 0x0
		private List<T> source; //Field offset: 0x0
		public List<T> <>3__source; //Field offset: 0x0
		private <>c__DisplayClass3_0<T> <>8__1; //Field offset: 0x0
		private Int32[] <>7__wrap1; //Field offset: 0x0
		private int <>7__wrap2; //Field offset: 0x0

		private override T System.Collections.Generic.IEnumerator<T>.Current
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
		public <OrderBy>d__3`1(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		[DebuggerHidden]
		private override T System.Collections.Generic.IEnumerator<T>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <Select>d__1 : IEnumerable<TResult>, IEnumerable, IEnumerator<TResult>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private TResult <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEnumerable<TSource> source; //Field offset: 0x0
		public IEnumerable<TSource> <>3__source; //Field offset: 0x0
		private Func<TSource, TResult> selector; //Field offset: 0x0
		public Func<TSource, TResult> <>3__selector; //Field offset: 0x0
		private IEnumerator<TSource> <>7__wrap1; //Field offset: 0x0

		private override TResult System.Collections.Generic.IEnumerator<TResult>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <Select>d__1`2(int <>1__state) { }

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
	[NullableContext(2)]
	public static T FirstOrDefault(ImmutableArray<T> collection, Func<T, Boolean> predicate) { }

	[Extension]
	public static T Last(Builder<T> source) { }

	[Extension]
	[IteratorStateMachine(typeof(<OrderBy>d__3`1))]
	public static IEnumerable<T> OrderBy(List<T> source, Comparison<T> comparison) { }

	[Extension]
	[IteratorStateMachine(typeof(<Select>d__1`2))]
	public static IEnumerable<TResult> Select(IEnumerable<TSource> source, Func<TSource, TResult> selector) { }

}

