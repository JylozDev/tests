namespace Models.Models.WorldEntitiesSet;

public class WorldEntitiesSetModel : IWorldEntitiesSetModel, IEnumerable<Int32>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__5 : IEnumerator<Int32>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private int <>2__current; //Field offset: 0x14
		public WorldEntitiesSetModel <>4__this; //Field offset: 0x18
		private Enumerator<Int32> <>7__wrap1; //Field offset: 0x20

		private override int System.Collections.Generic.IEnumerator<System.Int32>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 4
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 33
		}

		[DebuggerHidden]
		public <GetEnumerator>d__5(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override int System.Collections.Generic.IEnumerator<System.Int32>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private readonly HashSet<Int32> _set; //Field offset: 0x10

	public WorldEntitiesSetModel() { }

	public void Add(int id) { }

	public void Clear() { }

	public override bool Contains(int id) { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__5))]
	public override IEnumerator<Int32> GetEnumerator() { }

	public void Remove(int id) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

