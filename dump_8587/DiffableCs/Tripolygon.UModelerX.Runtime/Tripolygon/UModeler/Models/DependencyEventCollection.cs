namespace Tripolygon.UModeler.Models;

[DefaultMember("Item")]
internal class DependencyEventCollection : IEnumerable<DependencyEvent>, IEnumerable, IDisposable
{
	[CompilerGenerated]
	private sealed class <System-Collections-Generic-IEnumerable<Tripolygon-UModeler-Models-DependencyEvent>-GetEnumerator>d__8 : IEnumerator<DependencyEvent>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private DependencyEvent <>2__current; //Field offset: 0x18
		public DependencyEventCollection <>4__this; //Field offset: 0x20
		private DependencyEvent[] <>7__wrap1; //Field offset: 0x28
		private int <>7__wrap2; //Field offset: 0x30

		private override DependencyEvent System.Collections.Generic.IEnumerator<Tripolygon.UModeler.Models.DependencyEvent>.Current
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
		public <System-Collections-Generic-IEnumerable<Tripolygon-UModeler-Models-DependencyEvent>-GetEnumerator>d__8(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override DependencyEvent System.Collections.Generic.IEnumerator<Tripolygon.UModeler.Models.DependencyEvent>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <System-Collections-IEnumerable-GetEnumerator>d__9 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DependencyEventCollection <>4__this; //Field offset: 0x20
		private DependencyEvent[] <>7__wrap1; //Field offset: 0x28
		private int <>7__wrap2; //Field offset: 0x30

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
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
		public <System-Collections-IEnumerable-GetEnumerator>d__9(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private readonly DependencyEvent[] items; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 26
	}

	public DependencyEvent Item
	{
		 get { } //Length: 43
	}

	public DependencyEventCollection(Type type, PropertyInstance instance, Action<MemberInfo, Object[]> action) { }

	public override void Dispose() { }

	public int get_Count() { }

	public DependencyEvent get_Item(int index) { }

	public void Initialize() { }

	[IteratorStateMachine(typeof(<System-Collections-Generic-IEnumerable<Tripolygon-UModeler-Models-DependencyEvent>-GetEnumerator>d__8))]
	private override IEnumerator<DependencyEvent> System.Collections.Generic.IEnumerable<Tripolygon.UModeler.Models.DependencyEvent>.GetEnumerator() { }

	[IteratorStateMachine(typeof(<System-Collections-IEnumerable-GetEnumerator>d__9))]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

