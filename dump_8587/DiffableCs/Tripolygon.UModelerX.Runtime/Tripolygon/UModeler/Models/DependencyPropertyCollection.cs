namespace Tripolygon.UModeler.Models;

[DefaultMember("Item")]
internal class DependencyPropertyCollection : IEnumerable<DependencyProperty>, IEnumerable, IDisposable
{
	[CompilerGenerated]
	private sealed class <System-Collections-Generic-IEnumerable<Tripolygon-UModeler-Models-DependencyProperty>-GetEnumerator>d__8 : IEnumerator<DependencyProperty>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private DependencyProperty <>2__current; //Field offset: 0x18
		public DependencyPropertyCollection <>4__this; //Field offset: 0x20
		private DependencyProperty[] <>7__wrap1; //Field offset: 0x28
		private int <>7__wrap2; //Field offset: 0x30

		private override DependencyProperty System.Collections.Generic.IEnumerator<Tripolygon.UModeler.Models.DependencyProperty>.Current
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
		public <System-Collections-Generic-IEnumerable<Tripolygon-UModeler-Models-DependencyProperty>-GetEnumerator>d__8(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override DependencyProperty System.Collections.Generic.IEnumerator<Tripolygon.UModeler.Models.DependencyProperty>.get_Current() { }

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
		public DependencyPropertyCollection <>4__this; //Field offset: 0x20
		private DependencyProperty[] <>7__wrap1; //Field offset: 0x28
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

	private readonly DependencyProperty[] items; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 26
	}

	public DependencyProperty Item
	{
		 get { } //Length: 43
	}

	public DependencyPropertyCollection(Type type, PropertyInstance instance, Action<MemberInfo> action) { }

	public override void Dispose() { }

	public int get_Count() { }

	public DependencyProperty get_Item(int index) { }

	public void Initialize() { }

	[IteratorStateMachine(typeof(<System-Collections-Generic-IEnumerable<Tripolygon-UModeler-Models-DependencyProperty>-GetEnumerator>d__8))]
	private override IEnumerator<DependencyProperty> System.Collections.Generic.IEnumerable<Tripolygon.UModeler.Models.DependencyProperty>.GetEnumerator() { }

	[IteratorStateMachine(typeof(<System-Collections-IEnumerable-GetEnumerator>d__9))]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

