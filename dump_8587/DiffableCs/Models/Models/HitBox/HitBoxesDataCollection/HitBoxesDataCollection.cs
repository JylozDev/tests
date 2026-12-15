namespace Models.HitBox.HitBoxesDataCollection;

public class HitBoxesDataCollection : IHitBoxesDataCollection, IEnumerable<HitBoxesData>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__5 : IEnumerator<HitBoxesData>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private HitBoxesData <>2__current; //Field offset: 0x18
		public HitBoxesDataCollection <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x28

		private override HitBoxesData System.Collections.Generic.IEnumerator<Models.HitBox.Data.HitBoxesData>.Current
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
		public <GetEnumerator>d__5(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override HitBoxesData System.Collections.Generic.IEnumerator<Models.HitBox.Data.HitBoxesData>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private readonly int _capacity; //Field offset: 0x10
	private readonly HitBoxesData[] _array; //Field offset: 0x18

	public HitBoxesDataCollection(int capacity, Func<HitBoxesData> build) { }

	public override HitBoxesData Get(long tickIndex) { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__5))]
	public override IEnumerator<HitBoxesData> GetEnumerator() { }

	private int GetIndex(long value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

