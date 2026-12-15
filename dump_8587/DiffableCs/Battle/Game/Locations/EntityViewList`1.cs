namespace Game.Locations;

public class EntityViewList
{
	[CompilerGenerated]
	private sealed class <Where>d__4 : IEnumerable<ValueTuple`2<Int32, TView>>, IEnumerable, IEnumerator<ValueTuple`2<Int32, TView>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"EntityId", "View"})]
		private ValueTuple<Int32, TView> <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		public EntityViewList<TView> <>4__this; //Field offset: 0x0
		private Func<TView, Boolean> func; //Field offset: 0x0
		public Func<TView, Boolean> <>3__func; //Field offset: 0x0
		private int <i>5__2; //Field offset: 0x0
		private int <iMax>5__3; //Field offset: 0x0

		private override ValueTuple<Int32, TView> System.Collections.Generic.IEnumerator<(System.Int32EntityId,TViewView)>.Current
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
		public <Where>d__4(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<ValueTuple`2<Int32, TView>> System.Collections.Generic.IEnumerable<(System.Int32EntityId,TViewView)>.GetEnumerator() { }

		[DebuggerHidden]
		private override ValueTuple<Int32, TView> System.Collections.Generic.IEnumerator<(System.Int32EntityId,TViewView)>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[SerializeField]
	private List<Int32> _ids; //Field offset: 0x0
	[SerializeField]
	private List<TView> _views; //Field offset: 0x0

	public EntityViewList`1() { }

	public void AddRange(IEnumerable<ValueTuple`2<Int32, TView>> views) { }

	public void CopyTo(Dictionary<Int32, TView> dictionary) { }

	[IteratorStateMachine(typeof(<Where>d__4))]
	public IEnumerable<ValueTuple`2<Int32, TView>> Where(Func<TView, Boolean> func) { }

}

