namespace System.Collections.Immutable;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ImmutableDictionaryDebuggerProxy`2))]
[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
internal sealed class ImmutableDictionary : IImmutableDictionary<TKey, TValue>, IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<TKey, TValue>>, IImmutableDictionaryInternal<TKey, TValue>, IHashKeyCollection<TKey>, IDictionary<TKey, TValue>, ICollection<KeyValuePair`2<TKey, TValue>>, IDictionary, ICollection
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TKey, TValue> <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__107_0(KeyValuePair<Int32, HashBucket<TKey, TValue>> kv) { }

	}

	[CompilerGenerated]
	private sealed class <get_Keys>d__25 : IEnumerable<TKey>, IEnumerable, IEnumerator<TKey>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private TKey <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		public ImmutableDictionary<TKey, TValue> <>4__this; //Field offset: 0x0
		private Enumerator<HashBucket<TKey, TValue>> <>7__wrap1; //Field offset: 0x0
		private Enumerator<TKey, TValue> <>7__wrap2; //Field offset: 0x0

		private override TKey System.Collections.Generic.IEnumerator<TKey>.Current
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
		public <get_Keys>d__25(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<TKey> System.Collections.Generic.IEnumerable<TKey>.GetEnumerator() { }

		[DebuggerHidden]
		private override TKey System.Collections.Generic.IEnumerator<TKey>.get_Current() { }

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
	private sealed class <get_Values>d__27 : IEnumerable<TValue>, IEnumerable, IEnumerator<TValue>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private TValue <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		public ImmutableDictionary<TKey, TValue> <>4__this; //Field offset: 0x0
		private Enumerator<HashBucket<TKey, TValue>> <>7__wrap1; //Field offset: 0x0
		private Enumerator<TKey, TValue> <>7__wrap2; //Field offset: 0x0

		private override TValue System.Collections.Generic.IEnumerator<TValue>.Current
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
		public <get_Values>d__27(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<TValue> System.Collections.Generic.IEnumerable<TValue>.GetEnumerator() { }

		[DebuggerHidden]
		private override TValue System.Collections.Generic.IEnumerator<TValue>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(ImmutableDictionaryBuilderDebuggerProxy`2))]
	[DefaultMember("Item")]
	[Nullable(0)]
	internal sealed class Builder : IDictionary<TKey, TValue>, ICollection<KeyValuePair`2<TKey, TValue>>, IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair`2<TKey, TValue>>, IDictionary, ICollection
	{
		[CompilerGenerated]
		private sealed class <get_Keys>d__18 : IEnumerable<TKey>, IEnumerable, IEnumerator<TKey>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x0
			private TKey <>2__current; //Field offset: 0x0
			private int <>l__initialThreadId; //Field offset: 0x0
			public Builder<TKey, TValue> <>4__this; //Field offset: 0x0
			private Enumerator<TKey, TValue> <>7__wrap1; //Field offset: 0x0

			private override TKey System.Collections.Generic.IEnumerator<TKey>.Current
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
			public <get_Keys>d__18(int <>1__state) { }

			private void <>m__Finally1() { }

			private override bool MoveNext() { }

			[DebuggerHidden]
			private override IEnumerator<TKey> System.Collections.Generic.IEnumerable<TKey>.GetEnumerator() { }

			[DebuggerHidden]
			private override TKey System.Collections.Generic.IEnumerator<TKey>.get_Current() { }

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
		private sealed class <get_Values>d__22 : IEnumerable<TValue>, IEnumerable, IEnumerator<TValue>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x0
			private TValue <>2__current; //Field offset: 0x0
			private int <>l__initialThreadId; //Field offset: 0x0
			public Builder<TKey, TValue> <>4__this; //Field offset: 0x0
			private Enumerator<TKey, TValue> <>7__wrap1; //Field offset: 0x0

			private override TValue System.Collections.Generic.IEnumerator<TValue>.Current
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
			public <get_Values>d__22(int <>1__state) { }

			private void <>m__Finally1() { }

			private override bool MoveNext() { }

			[DebuggerHidden]
			private override IEnumerator<TValue> System.Collections.Generic.IEnumerable<TValue>.GetEnumerator() { }

			[DebuggerHidden]
			private override TValue System.Collections.Generic.IEnumerator<TValue>.get_Current() { }

			[DebuggerHidden]
			private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

			[DebuggerHidden]
			private override object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private override void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private override void System.IDisposable.Dispose() { }

		}

		private SortedInt32KeyNode<HashBucket<TKey, TValue>> _root; //Field offset: 0x0
		private Comparers<TKey, TValue> _comparers; //Field offset: 0x0
		private int _count; //Field offset: 0x0
		private ImmutableDictionary<TKey, TValue> _immutable; //Field offset: 0x0
		private int _version; //Field offset: 0x0
		private object _syncRoot; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 4
		}

		public override TValue Item
		{
			 get { } //Length: 199
			 set { } //Length: 280
		}

		public IEqualityComparer<TKey> KeyComparer
		{
			 get { } //Length: 27
			 set { } //Length: 555
		}

		public override IEnumerable<TKey> Keys
		{
			[IteratorStateMachine(typeof(<get_Keys>d__18))]
			 get { } //Length: 143
		}

		[Nullable(0)]
		private MutationInput<TKey, TValue> Origin
		{
			private get { } //Length: 58
		}

		[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 0, 0})]
		private SortedInt32KeyNode<HashBucket<TKey, TValue>> Root
		{
			private get { } //Length: 5
			private set { } //Length: 61
		}

		private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly
		{
			private get { } //Length: 3
		}

		private override ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.Keys
		{
			private get { } //Length: 78
		}

		private override ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.Values
		{
			private get { } //Length: 78
		}

		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private override bool System.Collections.ICollection.IsSynchronized
		{
			private get { } //Length: 3
		}

		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private override object System.Collections.ICollection.SyncRoot
		{
			private get { } //Length: 104
		}

		private override bool System.Collections.IDictionary.IsFixedSize
		{
			private get { } //Length: 3
		}

		private override bool System.Collections.IDictionary.IsReadOnly
		{
			private get { } //Length: 3
		}

		[Nullable(2)]
		private override object System.Collections.IDictionary.Item
		{
			private get { } //Length: 296
			private set { } //Length: 470
		}

		private override ICollection System.Collections.IDictionary.Keys
		{
			private get { } //Length: 78
		}

		private override ICollection System.Collections.IDictionary.Values
		{
			private get { } //Length: 78
		}

		public IEqualityComparer<TValue> ValueComparer
		{
			 get { } //Length: 27
			 set { } //Length: 186
		}

		public override IEnumerable<TValue> Values
		{
			[IteratorStateMachine(typeof(<get_Values>d__22))]
			 get { } //Length: 143
		}

		internal int Version
		{
			internal get { } //Length: 4
		}

		internal Builder(ImmutableDictionary<TKey, TValue> map) { }

		public override void Add(KeyValuePair<TKey, TValue> item) { }

		public override void Add(TKey key, TValue value) { }

		public void AddRange(IEnumerable<KeyValuePair`2<TKey, TValue>> items) { }

		private bool Apply(MutationResult<TKey, TValue> result) { }

		public override void Clear() { }

		public override bool Contains(KeyValuePair<TKey, TValue> item) { }

		public override bool ContainsKey(TKey key) { }

		public bool ContainsValue(TValue value) { }

		public override int get_Count() { }

		public override TValue get_Item(TKey key) { }

		public IEqualityComparer<TKey> get_KeyComparer() { }

		[IteratorStateMachine(typeof(<get_Keys>d__18))]
		public override IEnumerable<TKey> get_Keys() { }

		private MutationInput<TKey, TValue> get_Origin() { }

		private SortedInt32KeyNode<HashBucket<TKey, TValue>> get_Root() { }

		public IEqualityComparer<TValue> get_ValueComparer() { }

		[IteratorStateMachine(typeof(<get_Values>d__22))]
		public override IEnumerable<TValue> get_Values() { }

		internal int get_Version() { }

		[NullableContext(0)]
		public Enumerator<TKey, TValue> GetEnumerator() { }

		public TValue GetValueOrDefault(TKey key) { }

		public TValue GetValueOrDefault(TKey key, TValue defaultValue) { }

		public override bool Remove(KeyValuePair<TKey, TValue> item) { }

		public override bool Remove(TKey key) { }

		public void RemoveRange(IEnumerable<TKey> keys) { }

		public override void set_Item(TKey key, TValue value) { }

		public void set_KeyComparer(IEqualityComparer<TKey> value) { }

		private void set_Root(SortedInt32KeyNode<HashBucket<TKey, TValue>> value) { }

		public void set_ValueComparer(IEqualityComparer<TValue> value) { }

		private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) { }

		private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly() { }

		private override ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys() { }

		private override ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.get_Values() { }

		private override IEnumerator<KeyValuePair`2<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }

		private override void System.Collections.ICollection.CopyTo(Array array, int arrayIndex) { }

		private override bool System.Collections.ICollection.get_IsSynchronized() { }

		private override object System.Collections.ICollection.get_SyncRoot() { }

		private override void System.Collections.IDictionary.Add(object key, object value) { }

		private override bool System.Collections.IDictionary.Contains(object key) { }

		private override bool System.Collections.IDictionary.get_IsFixedSize() { }

		private override bool System.Collections.IDictionary.get_IsReadOnly() { }

		private override object System.Collections.IDictionary.get_Item(object key) { }

		private override ICollection System.Collections.IDictionary.get_Keys() { }

		private override ICollection System.Collections.IDictionary.get_Values() { }

		private override IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator() { }

		private override void System.Collections.IDictionary.Remove(object key) { }

		private override void System.Collections.IDictionary.set_Item(object key, object value) { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		public ImmutableDictionary<TKey, TValue> ToImmutable() { }

		public bool TryGetKey(TKey equalKey, out TKey actualKey) { }

		public override bool TryGetValue(TKey key, out TValue value) { }

	}

	[Nullable(0)]
	public sealed class Comparers : IEqualityComparer<HashBucket<TKey, TValue>>, IEqualityComparer<KeyValuePair`2<TKey, TValue>>
	{
		[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 0})]
		internal static readonly Comparers<TKey, TValue> Default; //Field offset: 0x0
		private readonly IEqualityComparer<TKey> _keyComparer; //Field offset: 0x0
		private readonly IEqualityComparer<TValue> _valueComparer; //Field offset: 0x0

		[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 0, 0})]
		internal IEqualityComparer<HashBucket<TKey, TValue>> HashBucketEqualityComparer
		{
			internal get { } //Length: 4
		}

		internal IEqualityComparer<TKey> KeyComparer
		{
			internal get { } //Length: 5
		}

		[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1})]
		internal IEqualityComparer<KeyValuePair`2<TKey, TValue>> KeyOnlyComparer
		{
			internal get { } //Length: 4
		}

		internal IEqualityComparer<TValue> ValueComparer
		{
			internal get { } //Length: 5
		}

		private static Comparers() { }

		internal Comparers(IEqualityComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer) { }

		[NullableContext(0)]
		public override bool Equals(HashBucket<TKey, TValue> x, HashBucket<TKey, TValue> y) { }

		internal static Comparers<TKey, TValue> Get(IEqualityComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer) { }

		internal IEqualityComparer<HashBucket<TKey, TValue>> get_HashBucketEqualityComparer() { }

		internal IEqualityComparer<TKey> get_KeyComparer() { }

		internal IEqualityComparer<KeyValuePair`2<TKey, TValue>> get_KeyOnlyComparer() { }

		internal IEqualityComparer<TValue> get_ValueComparer() { }

		[NullableContext(0)]
		public override int GetHashCode(HashBucket<TKey, TValue> obj) { }

		private override bool System.Collections.Generic.IEqualityComparer<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Equals(KeyValuePair<TKey, TValue> x, KeyValuePair<TKey, TValue> y) { }

		private override int System.Collections.Generic.IEqualityComparer<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetHashCode(KeyValuePair<TKey, TValue> obj) { }

		internal Comparers<TKey, TValue> WithValueComparer(IEqualityComparer<TValue> valueComparer) { }

	}

	[NullableContext(0)]
	internal struct Enumerator : IEnumerator<KeyValuePair`2<TKey, TValue>>, IEnumerator, IDisposable
	{
		private readonly Builder<TKey, TValue> _builder; //Field offset: 0x0
		private Enumerator<HashBucket<TKey, TValue>> _mapEnumerator; //Field offset: 0x0
		private Enumerator<TKey, TValue> _bucketEnumerator; //Field offset: 0x0
		private int _enumeratingBuilderVersion; //Field offset: 0x0

		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public override KeyValuePair<TKey, TValue> Current
		{
			 get { } //Length: 202
		}

		[Nullable(1)]
		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 122
		}

		internal Enumerator(SortedInt32KeyNode<HashBucket<TKey, TValue>> root, Builder<TKey, TValue> builder = null) { }

		public override void Dispose() { }

		public override KeyValuePair<TKey, TValue> get_Current() { }

		public override bool MoveNext() { }

		public override void Reset() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private void ThrowIfChanged() { }

	}

	[IsReadOnly]
	[NullableContext(0)]
	public struct HashBucket : IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable
	{
		public struct Enumerator : IEnumerator<KeyValuePair`2<TKey, TValue>>, IEnumerator, IDisposable
		{
			private enum Position : int
			{
				BeforeFirst = 0,
				First = 1,
				Additional = 2,
				End = 3,
			}

			private readonly HashBucket<TKey, TValue> _bucket; //Field offset: 0x0
			private Position<TKey, TValue> _currentPosition; //Field offset: 0x0
			private Enumerator<KeyValuePair<TKey, TValue>> _additionalEnumerator; //Field offset: 0x0

			[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
			public override KeyValuePair<TKey, TValue> Current
			{
				 get { } //Length: 255
			}

			[Nullable(1)]
			private override object System.Collections.IEnumerator.Current
			{
				private get { } //Length: 122
			}

			internal Enumerator(HashBucket<TKey, TValue> bucket) { }

			public override void Dispose() { }

			public override KeyValuePair<TKey, TValue> get_Current() { }

			public override bool MoveNext() { }

			public override void Reset() { }

			private override object System.Collections.IEnumerator.get_Current() { }

		}

		private readonly KeyValuePair<TKey, TValue> _firstValue; //Field offset: 0x0
		private readonly Node<KeyValuePair<TKey, TValue>> _additionalElements; //Field offset: 0x0

		[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1})]
		internal Node<KeyValuePair<TKey, TValue>> AdditionalElements
		{
			internal get { } //Length: 5
		}

		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		internal KeyValuePair<TKey, TValue> FirstValue
		{
			internal get { } //Length: 118
		}

		internal bool IsEmpty
		{
			internal get { } //Length: 9
		}

		private HashBucket(KeyValuePair<TKey, TValue> firstElement, Node<KeyValuePair<TKey, TValue>> additionalElements = null) { }

		internal HashBucket<TKey, TValue> Add(TKey key, TValue value, IEqualityComparer<KeyValuePair`2<TKey, TValue>> keyOnlyComparer, IEqualityComparer<TValue> valueComparer, KeyCollisionBehavior<TKey, TValue> behavior, out OperationResult<TKey, TValue> result) { }

		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		internal void Freeze() { }

		internal Node<KeyValuePair<TKey, TValue>> get_AdditionalElements() { }

		internal KeyValuePair<TKey, TValue> get_FirstValue() { }

		internal bool get_IsEmpty() { }

		public Enumerator<TKey, TValue> GetEnumerator() { }

		public virtual int GetHashCode() { }

		internal HashBucket<TKey, TValue> Remove(TKey key, IEqualityComparer<KeyValuePair`2<TKey, TValue>> keyOnlyComparer, out OperationResult<TKey, TValue> result) { }

		private override IEnumerator<KeyValuePair`2<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[NullableContext(1)]
		internal bool TryGetKey(TKey equalKey, Comparers<TKey, TValue> comparers, out TKey actualKey) { }

		[NullableContext(1)]
		internal bool TryGetValue(TKey key, Comparers<TKey, TValue> comparers, out TValue value) { }

	}

	[NullableContext(0)]
	public enum KeyCollisionBehavior : int
	{
		SetValue = 0,
		Skip = 1,
		ThrowIfValueDifferent = 2,
		ThrowAlways = 3,
	}

	[IsReadOnly]
	private struct MutationInput
	{
		private readonly SortedInt32KeyNode<HashBucket<TKey, TValue>> _root; //Field offset: 0x0
		private readonly Comparers<TKey, TValue> _comparers; //Field offset: 0x0

		internal Comparers<TKey, TValue> Comparers
		{
			internal get { } //Length: 5
		}

		internal IEqualityComparer<HashBucket<TKey, TValue>> HashBucketComparer
		{
			internal get { } //Length: 65
		}

		internal IEqualityComparer<TKey> KeyComparer
		{
			internal get { } //Length: 48
		}

		internal IEqualityComparer<KeyValuePair`2<TKey, TValue>> KeyOnlyComparer
		{
			internal get { } //Length: 65
		}

		internal SortedInt32KeyNode<HashBucket<TKey, TValue>> Root
		{
			internal get { } //Length: 4
		}

		internal IEqualityComparer<TValue> ValueComparer
		{
			internal get { } //Length: 48
		}

		internal MutationInput(SortedInt32KeyNode<HashBucket<TKey, TValue>> root, Comparers<TKey, TValue> comparers) { }

		internal MutationInput(ImmutableDictionary<TKey, TValue> map) { }

		internal Comparers<TKey, TValue> get_Comparers() { }

		internal IEqualityComparer<HashBucket<TKey, TValue>> get_HashBucketComparer() { }

		internal IEqualityComparer<TKey> get_KeyComparer() { }

		internal IEqualityComparer<KeyValuePair`2<TKey, TValue>> get_KeyOnlyComparer() { }

		internal SortedInt32KeyNode<HashBucket<TKey, TValue>> get_Root() { }

		internal IEqualityComparer<TValue> get_ValueComparer() { }

	}

	[IsReadOnly]
	private struct MutationResult
	{
		private readonly SortedInt32KeyNode<HashBucket<TKey, TValue>> _root; //Field offset: 0x0
		private readonly int _countAdjustment; //Field offset: 0x0

		internal int CountAdjustment
		{
			internal get { } //Length: 4
		}

		internal SortedInt32KeyNode<HashBucket<TKey, TValue>> Root
		{
			internal get { } //Length: 4
		}

		internal MutationResult(MutationInput<TKey, TValue> unchangedInput) { }

		internal MutationResult(SortedInt32KeyNode<HashBucket<TKey, TValue>> root, int countAdjustment) { }

		internal ImmutableDictionary<TKey, TValue> Finalize(ImmutableDictionary<TKey, TValue> priorMap) { }

		internal int get_CountAdjustment() { }

		internal SortedInt32KeyNode<HashBucket<TKey, TValue>> get_Root() { }

	}

	[NullableContext(0)]
	public enum OperationResult : int
	{
		AppliedWithoutSizeChange = 0,
		SizeChanged = 1,
		NoChangeRequired = 2,
	}

	public static readonly ImmutableDictionary<TKey, TValue> Empty; //Field offset: 0x0
	private static readonly Action<KeyValuePair`2<Int32, HashBucket<TKey, TValue>>> s_FreezeBucketAction; //Field offset: 0x0
	private readonly int _count; //Field offset: 0x0
	private readonly SortedInt32KeyNode<HashBucket<TKey, TValue>> _root; //Field offset: 0x0
	private readonly Comparers<TKey, TValue> _comparers; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 95
	}

	public bool IsEmpty
	{
		 get { } //Length: 8
	}

	public override TValue Item
	{
		 get { } //Length: 477
	}

	public override IEqualityComparer<TKey> KeyComparer
	{
		 get { } //Length: 27
	}

	public override IEnumerable<TKey> Keys
	{
		[IteratorStateMachine(typeof(<get_Keys>d__25))]
		 get { } //Length: 143
	}

	[Nullable(0)]
	private MutationInput<TKey, TValue> Origin
	{
		private get { } //Length: 47
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 0, 0})]
	internal SortedInt32KeyNode<HashBucket<TKey, TValue>> Root
	{
		internal get { } //Length: 5
	}

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly
	{
		private get { } //Length: 3
	}

	private override TValue System.Collections.Generic.IDictionary<TKey,TValue>.Item
	{
		private get { } //Length: 23
		private set { } //Length: 57
	}

	private override ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.Keys
	{
		private get { } //Length: 115
	}

	private override ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.Values
	{
		private get { } //Length: 115
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		private get { } //Length: 3
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private override object System.Collections.ICollection.SyncRoot
	{
		private get { } //Length: 4
	}

	private override bool System.Collections.IDictionary.IsFixedSize
	{
		private get { } //Length: 3
	}

	private override bool System.Collections.IDictionary.IsReadOnly
	{
		private get { } //Length: 3
	}

	[Nullable(2)]
	private override object System.Collections.IDictionary.Item
	{
		private get { } //Length: 141
		private set { } //Length: 57
	}

	private override ICollection System.Collections.IDictionary.Keys
	{
		private get { } //Length: 115
	}

	private override ICollection System.Collections.IDictionary.Values
	{
		private get { } //Length: 115
	}

	public IEqualityComparer<TValue> ValueComparer
	{
		 get { } //Length: 27
	}

	public override IEnumerable<TValue> Values
	{
		[IteratorStateMachine(typeof(<get_Values>d__27))]
		 get { } //Length: 143
	}

	private static ImmutableDictionary`2() { }

	private ImmutableDictionary`2(SortedInt32KeyNode<HashBucket<TKey, TValue>> root, Comparers<TKey, TValue> comparers, int count) { }

	private ImmutableDictionary`2(Comparers<TKey, TValue> comparers = null) { }

	public ImmutableDictionary<TKey, TValue> Add(TKey key, TValue value) { }

	private static MutationResult<TKey, TValue> Add(TKey key, TValue value, KeyCollisionBehavior<TKey, TValue> behavior, MutationInput<TKey, TValue> origin) { }

	public ImmutableDictionary<TKey, TValue> AddRange(IEnumerable<KeyValuePair`2<TKey, TValue>> pairs) { }

	private static MutationResult<TKey, TValue> AddRange(IEnumerable<KeyValuePair`2<TKey, TValue>> items, MutationInput<TKey, TValue> origin, KeyCollisionBehavior<TKey, TValue> collisionBehavior = 2) { }

	private ImmutableDictionary<TKey, TValue> AddRange(IEnumerable<KeyValuePair`2<TKey, TValue>> pairs, bool avoidToHashMap) { }

	public ImmutableDictionary<TKey, TValue> Clear() { }

	private static bool Contains(KeyValuePair<TKey, TValue> keyValuePair, MutationInput<TKey, TValue> origin) { }

	public override bool Contains(KeyValuePair<TKey, TValue> pair) { }

	private static bool ContainsKey(TKey key, MutationInput<TKey, TValue> origin) { }

	public override bool ContainsKey(TKey key) { }

	public override bool ContainsValue(TValue value) { }

	private static ImmutableDictionary<TKey, TValue> EmptyWithComparers(Comparers<TKey, TValue> comparers) { }

	public override int get_Count() { }

	public bool get_IsEmpty() { }

	public override TValue get_Item(TKey key) { }

	public override IEqualityComparer<TKey> get_KeyComparer() { }

	[IteratorStateMachine(typeof(<get_Keys>d__25))]
	public override IEnumerable<TKey> get_Keys() { }

	private MutationInput<TKey, TValue> get_Origin() { }

	internal SortedInt32KeyNode<HashBucket<TKey, TValue>> get_Root() { }

	public IEqualityComparer<TValue> get_ValueComparer() { }

	[IteratorStateMachine(typeof(<get_Values>d__27))]
	public override IEnumerable<TValue> get_Values() { }

	[NullableContext(0)]
	public Enumerator<TKey, TValue> GetEnumerator() { }

	public ImmutableDictionary<TKey, TValue> Remove(TKey key) { }

	private static MutationResult<TKey, TValue> Remove(TKey key, MutationInput<TKey, TValue> origin) { }

	public ImmutableDictionary<TKey, TValue> RemoveRange(IEnumerable<TKey> keys) { }

	public ImmutableDictionary<TKey, TValue> SetItem(TKey key, TValue value) { }

	public ImmutableDictionary<TKey, TValue> SetItems(IEnumerable<KeyValuePair`2<TKey, TValue>> items) { }

	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(KeyValuePair<TKey, TValue> item) { }

	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Clear() { }

	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly() { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(KeyValuePair<TKey, TValue> item) { }

	private override void System.Collections.Generic.IDictionary<TKey,TValue>.Add(TKey key, TValue value) { }

	private override TValue System.Collections.Generic.IDictionary<TKey,TValue>.get_Item(TKey key) { }

	private override ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys() { }

	private override ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.get_Values() { }

	private override bool System.Collections.Generic.IDictionary<TKey,TValue>.Remove(TKey key) { }

	private override void System.Collections.Generic.IDictionary<TKey,TValue>.set_Item(TKey key, TValue value) { }

	private override IEnumerator<KeyValuePair`2<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }

	private override void System.Collections.ICollection.CopyTo(Array array, int arrayIndex) { }

	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	private override object System.Collections.ICollection.get_SyncRoot() { }

	private override void System.Collections.IDictionary.Add(object key, object value) { }

	private override void System.Collections.IDictionary.Clear() { }

	private override bool System.Collections.IDictionary.Contains(object key) { }

	private override bool System.Collections.IDictionary.get_IsFixedSize() { }

	private override bool System.Collections.IDictionary.get_IsReadOnly() { }

	private override object System.Collections.IDictionary.get_Item(object key) { }

	private override ICollection System.Collections.IDictionary.get_Keys() { }

	private override ICollection System.Collections.IDictionary.get_Values() { }

	private override IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator() { }

	private override void System.Collections.IDictionary.Remove(object key) { }

	private override void System.Collections.IDictionary.set_Item(object key, object value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private override IImmutableDictionary<TKey, TValue> System.Collections.Immutable.IImmutableDictionary<TKey,TValue>.Add(TKey key, TValue value) { }

	private override IImmutableDictionary<TKey, TValue> System.Collections.Immutable.IImmutableDictionary<TKey,TValue>.AddRange(IEnumerable<KeyValuePair`2<TKey, TValue>> pairs) { }

	private override IImmutableDictionary<TKey, TValue> System.Collections.Immutable.IImmutableDictionary<TKey,TValue>.Clear() { }

	private override IImmutableDictionary<TKey, TValue> System.Collections.Immutable.IImmutableDictionary<TKey,TValue>.Remove(TKey key) { }

	private override IImmutableDictionary<TKey, TValue> System.Collections.Immutable.IImmutableDictionary<TKey,TValue>.RemoveRange(IEnumerable<TKey> keys) { }

	private override IImmutableDictionary<TKey, TValue> System.Collections.Immutable.IImmutableDictionary<TKey,TValue>.SetItem(TKey key, TValue value) { }

	private override IImmutableDictionary<TKey, TValue> System.Collections.Immutable.IImmutableDictionary<TKey,TValue>.SetItems(IEnumerable<KeyValuePair`2<TKey, TValue>> items) { }

	public Builder<TKey, TValue> ToBuilder() { }

	private static bool TryCastToImmutableMap(IEnumerable<KeyValuePair`2<TKey, TValue>> sequence, out ImmutableDictionary<TKey, TValue>& other) { }

	public override bool TryGetKey(TKey equalKey, out TKey actualKey) { }

	private static bool TryGetKey(TKey equalKey, MutationInput<TKey, TValue> origin, out TKey actualKey) { }

	private static bool TryGetValue(TKey key, MutationInput<TKey, TValue> origin, out TValue value) { }

	public override bool TryGetValue(TKey key, out TValue value) { }

	private static SortedInt32KeyNode<HashBucket<TKey, TValue>> UpdateRoot(SortedInt32KeyNode<HashBucket<TKey, TValue>> root, int hashCode, HashBucket<TKey, TValue> newBucket, IEqualityComparer<HashBucket<TKey, TValue>> hashBucketComparer) { }

	public ImmutableDictionary<TKey, TValue> WithComparers(IEqualityComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer) { }

	public ImmutableDictionary<TKey, TValue> WithComparers(IEqualityComparer<TKey> keyComparer) { }

	private static ImmutableDictionary<TKey, TValue> Wrap(SortedInt32KeyNode<HashBucket<TKey, TValue>> root, Comparers<TKey, TValue> comparers, int count) { }

	private ImmutableDictionary<TKey, TValue> Wrap(SortedInt32KeyNode<HashBucket<TKey, TValue>> root, int adjustedCountIfDifferentRoot) { }

}

