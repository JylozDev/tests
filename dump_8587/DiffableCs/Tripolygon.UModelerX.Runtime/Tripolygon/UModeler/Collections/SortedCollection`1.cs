namespace Tripolygon.UModeler.Collections;

[DefaultMember("Item")]
public class SortedCollection : ICollection<T>, IEnumerable<T>, IEnumerable, INotifyCollectionChanged, INotifyPropertyChanged
{
	[CompilerGenerated]
	private sealed class <System-Collections-Generic-IEnumerable<T>-GetEnumerator>d__22 : IEnumerator<T>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private T <>2__current; //Field offset: 0x0
		public SortedCollection<T> <>4__this; //Field offset: 0x0
		private IEnumerator<T> <>7__wrap1; //Field offset: 0x0

		private override T System.Collections.Generic.IEnumerator<T>.Current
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
		public <System-Collections-Generic-IEnumerable<T>-GetEnumerator>d__22(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override T System.Collections.Generic.IEnumerator<T>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <System-Collections-IEnumerable-GetEnumerator>d__23 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private object <>2__current; //Field offset: 0x0
		public SortedCollection<T> <>4__this; //Field offset: 0x0
		private IEnumerator<T> <>7__wrap1; //Field offset: 0x0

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
		public <System-Collections-IEnumerable-GetEnumerator>d__23(int <>1__state) { }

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

	private readonly ObservableCollection<T> itemList; //Field offset: 0x0
	private readonly Comparison<T> comparison; //Field offset: 0x0
	[CompilerGenerated]
	private NotifyCollectionChangedEventHandler CollectionChanged; //Field offset: 0x0
	[CompilerGenerated]
	private PropertyChangedEventHandler PropertyChanged; //Field offset: 0x0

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

	public override int Count
	{
		 get { } //Length: 42
	}

	public T Item
	{
		 get { } //Length: 65
	}

	private override bool System.Collections.Generic.ICollection<T>.IsReadOnly
	{
		private get { } //Length: 3
	}

	public SortedCollection`1(Comparison<T> comparison) { }

	[CompilerGenerated]
	private void <.ctor>b__2_0(object s, NotifyCollectionChangedEventArgs e) { }

	[CompilerGenerated]
	private void <.ctor>b__2_1(object s, PropertyChangedEventArgs e) { }

	public override void Add(T item) { }

	[CompilerGenerated]
	public override void add_CollectionChanged(NotifyCollectionChangedEventHandler value) { }

	[CompilerGenerated]
	public override void add_PropertyChanged(PropertyChangedEventHandler value) { }

	public override void Clear() { }

	public override bool Contains(T item) { }

	public override int get_Count() { }

	public T get_Item(int index) { }

	public int IndexOf(T item) { }

	public void Move(T item) { }

	public override bool Remove(T item) { }

	[CompilerGenerated]
	public override void remove_CollectionChanged(NotifyCollectionChangedEventHandler value) { }

	[CompilerGenerated]
	public override void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	private override void System.Collections.Generic.ICollection<T>.CopyTo(T[] array, int arrayIndex) { }

	private override bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	[IteratorStateMachine(typeof(<System-Collections-Generic-IEnumerable<T>-GetEnumerator>d__22))]
	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	[IteratorStateMachine(typeof(<System-Collections-IEnumerable-GetEnumerator>d__23))]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

