namespace Tripolygon.UModelerX.Runtime;

[DefaultMember("Item")]
public class UMXCommandCollection : IEnumerable<Object>, IEnumerable, INotifyPropertyChanged, INotifyCollectionChanged
{
	[CompilerGenerated]
	private sealed class <System-Collections-Generic-IEnumerable<System-Object>-GetEnumerator>d__30 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UMXCommandCollection <>4__this; //Field offset: 0x20
		private Enumerator<Object> <>7__wrap1; //Field offset: 0x28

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
		public <System-Collections-Generic-IEnumerable<System-Object>-GetEnumerator>d__30(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class <System-Collections-IEnumerable-GetEnumerator>d__31 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UMXCommandCollection <>4__this; //Field offset: 0x20
		private Enumerator<Object> <>7__wrap1; //Field offset: 0x28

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
		public <System-Collections-IEnumerable-GetEnumerator>d__31(int <>1__state) { }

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

	private readonly List<Object> items; //Field offset: 0x10
	private object current; //Field offset: 0x18
	private int currentIndex; //Field offset: 0x20
	[CompilerGenerated]
	private PropertyChangedEventHandler PropertyChanged; //Field offset: 0x28
	[CompilerGenerated]
	private NotifyCollectionChangedEventHandler CollectionChanged; //Field offset: 0x30

	public override event NotifyCollectionChangedEventHandler CollectionChanged
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public override event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public int Count
	{
		 get { } //Length: 60
	}

	public internal object Current
	{
		 get { } //Length: 5
		internal set { } //Length: 137
	}

	public internal int CurrentIndex
	{
		 get { } //Length: 4
		internal set { } //Length: 124
	}

	public object Item
	{
		 get { } //Length: 81
	}

	public UMXCommandCollection() { }

	internal void Add(object item) { }

	[CompilerGenerated]
	public override void add_CollectionChanged(NotifyCollectionChangedEventHandler value) { }

	[CompilerGenerated]
	public override void add_PropertyChanged(PropertyChangedEventHandler value) { }

	internal void Clear() { }

	public int get_Count() { }

	public object get_Current() { }

	public int get_CurrentIndex() { }

	public object get_Item(int index) { }

	public int IndexOf(object item) { }

	internal void Insert(int index, object item) { }

	protected void InvokePropertyChangedEvent(string propertyName) { }

	private void OnCollectionChanged(NotifyCollectionChangedEventArgs e) { }

	protected override void OnPropertyChanged(PropertyChangedEventArgs e) { }

	internal void Remove(object item) { }

	[CompilerGenerated]
	public override void remove_CollectionChanged(NotifyCollectionChangedEventHandler value) { }

	[CompilerGenerated]
	public override void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	internal void RemoveAt(int index) { }

	internal void Replace(int index, object item) { }

	internal void set_Current(object value) { }

	internal void set_CurrentIndex(int value) { }

	[IteratorStateMachine(typeof(<System-Collections-Generic-IEnumerable<System-Object>-GetEnumerator>d__30))]
	private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

	[IteratorStateMachine(typeof(<System-Collections-IEnumerable-GetEnumerator>d__31))]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

