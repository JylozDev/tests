namespace Tripolygon.UModeler.Models;

[DefaultMember("Item")]
internal class ScopeAffectionCollection : IEnumerable<ScopeAffection>, IEnumerable, IDisposable
{
	[CompilerGenerated]
	private sealed class <System-Collections-Generic-IEnumerable<Tripolygon-UModeler-Models-ScopeAffection>-GetEnumerator>d__7 : IEnumerator<ScopeAffection>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ScopeAffection <>2__current; //Field offset: 0x18
		public ScopeAffectionCollection <>4__this; //Field offset: 0x20
		private ScopeAffection[] <>7__wrap1; //Field offset: 0x28
		private int <>7__wrap2; //Field offset: 0x30

		private override ScopeAffection System.Collections.Generic.IEnumerator<Tripolygon.UModeler.Models.ScopeAffection>.Current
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
		public <System-Collections-Generic-IEnumerable<Tripolygon-UModeler-Models-ScopeAffection>-GetEnumerator>d__7(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override ScopeAffection System.Collections.Generic.IEnumerator<Tripolygon.UModeler.Models.ScopeAffection>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <System-Collections-IEnumerable-GetEnumerator>d__8 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ScopeAffectionCollection <>4__this; //Field offset: 0x20
		private ScopeAffection[] <>7__wrap1; //Field offset: 0x28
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
		public <System-Collections-IEnumerable-GetEnumerator>d__8(int <>1__state) { }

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

	private readonly ScopeAffection[] items; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 26
	}

	public ScopeAffection Item
	{
		 get { } //Length: 43
	}

	public ScopeAffectionCollection(Type type, PropertyInstance instance, Action<ScopeAffectionInfo> action) { }

	public override void Dispose() { }

	public int get_Count() { }

	public ScopeAffection get_Item(int index) { }

	[IteratorStateMachine(typeof(<System-Collections-Generic-IEnumerable<Tripolygon-UModeler-Models-ScopeAffection>-GetEnumerator>d__7))]
	private override IEnumerator<ScopeAffection> System.Collections.Generic.IEnumerable<Tripolygon.UModeler.Models.ScopeAffection>.GetEnumerator() { }

	[IteratorStateMachine(typeof(<System-Collections-IEnumerable-GetEnumerator>d__8))]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

