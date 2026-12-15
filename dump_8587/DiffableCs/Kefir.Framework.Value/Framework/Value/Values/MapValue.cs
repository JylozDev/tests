namespace Framework.Value.Values;

[DefaultMember("Item")]
[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class MapValue : KeyValueCollectionValue<IValue>
{
	[CompilerGenerated]
	private sealed class <AsDictionary>d__1 : IEnumerable<KeyValuePair`2<String, IValue>>, IEnumerable, IEnumerator<KeyValuePair`2<String, IValue>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private KeyValuePair<String, IValue> <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x28
		[Nullable(0)]
		public MapValue <>4__this; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
		private IEnumerator<KeyValuePair`2<IValue, IValue>> <>7__wrap1; //Field offset: 0x38

		private override KeyValuePair<String, IValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,Framework.Value.Values.IValue>>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 11
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 69
		}

		[DebuggerHidden]
		public <AsDictionary>d__1(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<KeyValuePair`2<String, IValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.String,Framework.Value.Values.IValue>>.GetEnumerator() { }

		[DebuggerHidden]
		private override KeyValuePair<String, IValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,Framework.Value.Values.IValue>>.get_Current() { }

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
	private sealed class <get_Keys>d__14 : IEnumerable<String>, IEnumerable, IEnumerator<String>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public MapValue <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<IValue> <>7__wrap1; //Field offset: 0x30

		private override string System.Collections.Generic.IEnumerator<System.String>.Current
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
		public <get_Keys>d__14(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<String> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

		[DebuggerHidden]
		private override string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}


	public virtual IValue Item
	{
		 get { } //Length: 174
	}

	public virtual IValue Item
	{
		 get { } //Length: 88
	}

	public virtual IEnumerable<String> Keys
	{
		[IteratorStateMachine(typeof(<get_Keys>d__14))]
		 get { } //Length: 113
	}

	public MapValue(IReadOnlyDictionary<IValue, IValue> items) { }

	[IteratorStateMachine(typeof(<AsDictionary>d__1))]
	public virtual IEnumerable<KeyValuePair`2<String, IValue>> AsDictionary() { }

	public virtual IEnumerable<KeyValuePair`2<IValue, IValue>> AsMap() { }

	public virtual bool Contains(string key) { }

	public virtual bool Contains(IValue key) { }

	public virtual IValue get_Item(string key) { }

	public virtual IValue get_Item(IValue key) { }

	[IteratorStateMachine(typeof(<get_Keys>d__14))]
	public virtual IEnumerable<String> get_Keys() { }

	public virtual string ToString() { }

	public virtual IValue TryGetNode(string key) { }

	public virtual IValue TryGetNode(IValue key) { }

	public virtual bool TryGetValue(string key, out IValue value) { }

	public virtual bool TryGetValue(IValue key, out IValue value) { }

	public virtual void Write(IStream stream) { }

}

