namespace System.Text.Json;

[DefaultMember("Item")]
internal sealed class JsonPropertyDictionary
{
	[DefaultMember("Item")]
	private sealed class KeyCollection : IList<String>, ICollection<String>, IEnumerable<String>, IEnumerable
	{
		[CompilerGenerated]
		private sealed class <GetEnumerator>d__14 : IEnumerator<String>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x0
			private string <>2__current; //Field offset: 0x0
			public KeyCollection<T> <>4__this; //Field offset: 0x0
			private Enumerator<KeyValuePair<String, T>> <>7__wrap1; //Field offset: 0x0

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
			public <GetEnumerator>d__14(int <>1__state) { }

			private void <>m__Finally1() { }

			private override bool MoveNext() { }

			[DebuggerHidden]
			private override string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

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
			private int <>1__state; //Field offset: 0x0
			private object <>2__current; //Field offset: 0x0
			public KeyCollection<T> <>4__this; //Field offset: 0x0
			private Enumerator<KeyValuePair<String, T>> <>7__wrap1; //Field offset: 0x0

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

		private readonly JsonPropertyDictionary<T> _parent; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 42
		}

		public override bool IsReadOnly
		{
			 get { } //Length: 3
		}

		public override string Item
		{
			 get { } //Length: 68
			 set { } //Length: 27
		}

		public KeyCollection(JsonPropertyDictionary<T> jsonObject) { }

		public override void Add(string propertyName) { }

		public override void Clear() { }

		public override bool Contains(string propertyName) { }

		public override void CopyTo(String[] propertyNameArray, int index) { }

		public override int get_Count() { }

		public override bool get_IsReadOnly() { }

		public override string get_Item(int index) { }

		[IteratorStateMachine(typeof(<GetEnumerator>d__14))]
		public override IEnumerator<String> GetEnumerator() { }

		public override int IndexOf(string item) { }

		public override void Insert(int index, string item) { }

		public override void RemoveAt(int index) { }

		public override void set_Item(int index, string value) { }

		private override bool System.Collections.Generic.ICollection<System.String>.Remove(string propertyName) { }

		[IteratorStateMachine(typeof(<System-Collections-IEnumerable-GetEnumerator>d__9))]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	[DefaultMember("Item")]
	private sealed class ValueCollection : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
	{
		[CompilerGenerated]
		private sealed class <GetEnumerator>d__14 : IEnumerator<T>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x0
			private T <>2__current; //Field offset: 0x0
			public ValueCollection<T> <>4__this; //Field offset: 0x0
			private Enumerator<KeyValuePair<String, T>> <>7__wrap1; //Field offset: 0x0

			private override T System.Collections.Generic.IEnumerator<T>.Current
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
			public <GetEnumerator>d__14(int <>1__state) { }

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
		private sealed class <System-Collections-IEnumerable-GetEnumerator>d__9 : IEnumerator<Object>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x0
			private object <>2__current; //Field offset: 0x0
			public ValueCollection<T> <>4__this; //Field offset: 0x0
			private Enumerator<KeyValuePair<String, T>> <>7__wrap1; //Field offset: 0x0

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

		private readonly JsonPropertyDictionary<T> _parent; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 42
		}

		public override bool IsReadOnly
		{
			 get { } //Length: 3
		}

		public override T Item
		{
			 get { } //Length: 68
			 set { } //Length: 27
		}

		public ValueCollection(JsonPropertyDictionary<T> jsonObject) { }

		public override void Add(T jsonNode) { }

		public override void Clear() { }

		public override bool Contains(T jsonNode) { }

		public override void CopyTo(T[] nodeArray, int index) { }

		public override int get_Count() { }

		public override bool get_IsReadOnly() { }

		public override T get_Item(int index) { }

		[IteratorStateMachine(typeof(<GetEnumerator>d__14))]
		public override IEnumerator<T> GetEnumerator() { }

		public override int IndexOf(T item) { }

		public override void Insert(int index, T item) { }

		public override void RemoveAt(int index) { }

		public override void set_Item(int index, T value) { }

		private override bool System.Collections.Generic.ICollection<T>.Remove(T node) { }

		[IteratorStateMachine(typeof(<System-Collections-IEnumerable-GetEnumerator>d__9))]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private const int ListToDictionaryThreshold = 9; //Field offset: 0x0
	private Dictionary<String, T> _propertyDictionary; //Field offset: 0x0
	private readonly List<KeyValuePair`2<String, T>> _propertyList; //Field offset: 0x0
	private readonly StringComparer _stringComparer; //Field offset: 0x0
	[CompilerGenerated]
	private bool <IsReadOnly>k__BackingField; //Field offset: 0x0
	private KeyCollection<T> _keyCollection; //Field offset: 0x0
	private ValueCollection<T> _valueCollection; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 26
	}

	public bool IsReadOnly
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public T Item
	{
		 get { } //Length: 79
		 set { } //Length: 47
	}

	public IList<String> Keys
	{
		 get { } //Length: 160
	}

	public List<KeyValuePair`2<String, T>> List
	{
		 get { } //Length: 5
	}

	public IList<T> Values
	{
		 get { } //Length: 23
	}

	public JsonPropertyDictionary`1(bool caseInsensitive) { }

	public JsonPropertyDictionary`1(bool caseInsensitive, int capacity) { }

	public void Add(KeyValuePair<String, T> property) { }

	public void Add(string propertyName, T value) { }

	private void AddValue(string propertyName, T value) { }

	public void Clear() { }

	public bool Contains(KeyValuePair<String, T> item) { }

	public bool ContainsKey(string propertyName) { }

	private bool ContainsProperty(string propertyName) { }

	internal bool ContainsValue(T value) { }

	public void CopyTo(KeyValuePair<String, T>[] array, int index) { }

	private void CreateDictionaryIfThresholdMet() { }

	public Nullable<KeyValuePair`2<String, T>> FindValue(T value) { }

	private int FindValueIndex(string propertyName) { }

	public int get_Count() { }

	[CompilerGenerated]
	public bool get_IsReadOnly() { }

	public T get_Item(string propertyName) { }

	public IList<String> get_Keys() { }

	public List<KeyValuePair`2<String, T>> get_List() { }

	public IList<T> get_Values() { }

	public Enumerator<KeyValuePair<String, T>> GetEnumerator() { }

	public IList<String> GetKeyCollection() { }

	public IList<T> GetValueCollection() { }

	public bool Remove(string propertyName) { }

	[CompilerGenerated]
	public void set_IsReadOnly(bool value) { }

	public void set_Item(string propertyName, T value) { }

	public T SetValue(string propertyName, T value, out bool valueAlreadyInDictionary) { }

	public bool TryAdd(string propertyName, T value) { }

	internal bool TryAddValue(string propertyName, T value) { }

	public bool TryGetPropertyValue(string propertyName, out T value) { }

	public bool TryGetValue(string propertyName, out T value) { }

	public bool TryRemoveProperty(string propertyName, out T existing) { }

}

