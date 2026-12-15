namespace Framework.Value.Values;

[DefaultMember("Item")]
[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class DictionaryValue : KeyValueCollectionValue<String>
{
	[CompilerGenerated]
	private sealed class <AsMap>d__2 : IEnumerable<KeyValuePair`2<IValue, IValue>>, IEnumerable, IEnumerator<KeyValuePair`2<IValue, IValue>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private KeyValuePair<IValue, IValue> <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x28
		[Nullable(0)]
		public DictionaryValue <>4__this; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
		private IEnumerator<KeyValuePair`2<String, IValue>> <>7__wrap1; //Field offset: 0x38

		private override KeyValuePair<IValue, IValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<Framework.Value.Values.IValue,Framework.Value.Values.IValue>>.Current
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
		public <AsMap>d__2(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<KeyValuePair`2<IValue, IValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<Framework.Value.Values.IValue,Framework.Value.Values.IValue>>.GetEnumerator() { }

		[DebuggerHidden]
		private override KeyValuePair<IValue, IValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<Framework.Value.Values.IValue,Framework.Value.Values.IValue>>.get_Current() { }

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
		 get { } //Length: 195
	}

	public virtual IValue Item
	{
		 get { } //Length: 110
	}

	public virtual IEnumerable<String> Keys
	{
		 get { } //Length: 73
	}

	public DictionaryValue(IReadOnlyDictionary<String, IValue> items) { }

	public virtual IEnumerable<KeyValuePair`2<String, IValue>> AsDictionary() { }

	[IteratorStateMachine(typeof(<AsMap>d__2))]
	public virtual IEnumerable<KeyValuePair`2<IValue, IValue>> AsMap() { }

	public virtual bool Contains(string key) { }

	public virtual bool Contains(IValue key) { }

	public virtual IValue get_Item(string key) { }

	public virtual IValue get_Item(IValue key) { }

	public virtual IEnumerable<String> get_Keys() { }

	public virtual string ToString() { }

	public virtual IValue TryGetNode(string key) { }

	public virtual IValue TryGetNode(IValue key) { }

	public virtual bool TryGetValue(string key, out IValue value) { }

	public virtual bool TryGetValue(IValue key, out IValue value) { }

	public virtual void Write(IStream stream) { }

}

