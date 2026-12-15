namespace Tripolygon.UModeler.Models;

[DefaultMember("Item")]
public sealed class UMPropertyDescriptorCollection : IEnumerable<UMPropertyDescriptor>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <System-Collections-Generic-IEnumerable<Tripolygon-UModeler-Models-UMPropertyDescriptor>-GetEnumerator>d__9 : IEnumerator<UMPropertyDescriptor>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private UMPropertyDescriptor <>2__current; //Field offset: 0x18
		public UMPropertyDescriptorCollection <>4__this; //Field offset: 0x20
		private IEnumerator <>7__wrap1; //Field offset: 0x28

		private override UMPropertyDescriptor System.Collections.Generic.IEnumerator<Tripolygon.UModeler.Models.UMPropertyDescriptor>.Current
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
		public <System-Collections-Generic-IEnumerable<Tripolygon-UModeler-Models-UMPropertyDescriptor>-GetEnumerator>d__9(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override UMPropertyDescriptor System.Collections.Generic.IEnumerator<Tripolygon.UModeler.Models.UMPropertyDescriptor>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <System-Collections-IEnumerable-GetEnumerator>d__10 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UMPropertyDescriptorCollection <>4__this; //Field offset: 0x20
		private IEnumerator <>7__wrap1; //Field offset: 0x28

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
		public <System-Collections-IEnumerable-GetEnumerator>d__10(int <>1__state) { }

		private void <>m__Finally1() { }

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

	private readonly OrderedDictionary descriptorByName; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 29
	}

	public UMPropertyDescriptor Item
	{
		 get { } //Length: 184
	}

	public UMPropertyDescriptor Item
	{
		 get { } //Length: 190
	}

	internal UMPropertyDescriptorCollection(UMPropertyDescriptor[] descriptors) { }

	public bool ContainsKey(string name) { }

	public int get_Count() { }

	public UMPropertyDescriptor get_Item(int index) { }

	public UMPropertyDescriptor get_Item(string name) { }

	[IteratorStateMachine(typeof(<System-Collections-Generic-IEnumerable<Tripolygon-UModeler-Models-UMPropertyDescriptor>-GetEnumerator>d__9))]
	private override IEnumerator<UMPropertyDescriptor> System.Collections.Generic.IEnumerable<Tripolygon.UModeler.Models.UMPropertyDescriptor>.GetEnumerator() { }

	[IteratorStateMachine(typeof(<System-Collections-IEnumerable-GetEnumerator>d__10))]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

