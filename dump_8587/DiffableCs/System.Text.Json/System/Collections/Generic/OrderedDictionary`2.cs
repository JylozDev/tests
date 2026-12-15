namespace System.Collections.Generic;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(IDictionaryDebugView`2))]
[DefaultMember("Item")]
internal sealed class OrderedDictionary : IDictionary<TKey, TValue>, ICollection<KeyValuePair`2<TKey, TValue>>, IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair`2<TKey, TValue>>, IDictionary, ICollection, IList<KeyValuePair`2<TKey, TValue>>, IReadOnlyList<KeyValuePair`2<TKey, TValue>>, IList
{
	private struct Entry
	{
		public int Next; //Field offset: 0x0
		public uint HashCode; //Field offset: 0x0
		public TKey Key; //Field offset: 0x0
		public TValue Value; //Field offset: 0x0

	}

	internal struct Enumerator : IEnumerator<KeyValuePair`2<TKey, TValue>>, IEnumerator, IDisposable, IDictionaryEnumerator
	{
		private readonly OrderedDictionary<TKey, TValue> _dictionary; //Field offset: 0x0
		private readonly int _version; //Field offset: 0x0
		private readonly bool _useDictionaryEntry; //Field offset: 0x0
		private int _index; //Field offset: 0x0
		[CompilerGenerated]
		private KeyValuePair<TKey, TValue> <Current>k__BackingField; //Field offset: 0x0

		public private override KeyValuePair<TKey, TValue> Current
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 11
			[CompilerGenerated]
			private set { } //Length: 18
		}

		private override DictionaryEntry System.Collections.IDictionaryEnumerator.Entry
		{
			[IsReadOnly]
			private get { } //Length: 188
		}

		private override object System.Collections.IDictionaryEnumerator.Key
		{
			[IsReadOnly]
			private get { } //Length: 93
		}

		private override object System.Collections.IDictionaryEnumerator.Value
		{
			[IsReadOnly]
			private get { } //Length: 87
		}

		private override object System.Collections.IEnumerator.Current
		{
			[IsReadOnly]
			private get { } //Length: 308
		}

		internal Enumerator(OrderedDictionary<TKey, TValue> dictionary, bool useDictionaryEntry) { }

		[CompilerGenerated]
		[IsReadOnly]
		public override KeyValuePair<TKey, TValue> get_Current() { }

		public override bool MoveNext() { }

		[CompilerGenerated]
		private void set_Current(KeyValuePair<TKey, TValue> value) { }

		[IsReadOnly]
		private override DictionaryEntry System.Collections.IDictionaryEnumerator.get_Entry() { }

		[IsReadOnly]
		private override object System.Collections.IDictionaryEnumerator.get_Key() { }

		[IsReadOnly]
		private override object System.Collections.IDictionaryEnumerator.get_Value() { }

		[IsReadOnly]
		private override object System.Collections.IEnumerator.get_Current() { }

		private override void System.Collections.IEnumerator.Reset() { }

		[IsReadOnly]
		private override void System.IDisposable.Dispose() { }

	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(ICollectionDebugView`1))]
	internal sealed class KeyCollection : IList<TKey>, ICollection<TKey>, IEnumerable<TKey>, IEnumerable, IReadOnlyList<TKey>, IReadOnlyCollection<TKey>, IList, ICollection
	{
		internal struct Enumerator : IEnumerator<TKey>, IEnumerator, IDisposable
		{
			private Enumerator<TKey, TValue> _enumerator; //Field offset: 0x0

			public override TKey Current
			{
				 get { } //Length: 93
			}

			private override object System.Collections.IEnumerator.Current
			{
				private get { } //Length: 122
			}

			internal Enumerator(OrderedDictionary<TKey, TValue> dictionary) { }

			public override TKey get_Current() { }

			public override bool MoveNext() { }

			private override object System.Collections.IEnumerator.get_Current() { }

			private override void System.Collections.IEnumerator.Reset() { }

			[IsReadOnly]
			private override void System.IDisposable.Dispose() { }

		}

		private readonly OrderedDictionary<TKey, TValue> _dictionary; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 165
		}

		private override bool System.Collections.Generic.ICollection<TKey>.IsReadOnly
		{
			private get { } //Length: 3
		}

		private override TKey System.Collections.Generic.IList<TKey>.Item
		{
			private get { } //Length: 62
			private set { } //Length: 57
		}

		private override TKey System.Collections.Generic.IReadOnlyList<TKey>.Item
		{
			private get { } //Length: 62
		}

		private override bool System.Collections.ICollection.IsSynchronized
		{
			private get { } //Length: 3
		}

		private override object System.Collections.ICollection.SyncRoot
		{
			private get { } //Length: 73
		}

		private override bool System.Collections.IList.IsFixedSize
		{
			private get { } //Length: 3
		}

		private override bool System.Collections.IList.IsReadOnly
		{
			private get { } //Length: 3
		}

		private override object System.Collections.IList.Item
		{
			private get { } //Length: 62
			private set { } //Length: 57
		}

		internal KeyCollection(OrderedDictionary<TKey, TValue> dictionary) { }

		public override bool Contains(TKey key) { }

		public override void CopyTo(TKey[] array, int arrayIndex) { }

		public override int get_Count() { }

		public Enumerator<TKey, TValue> GetEnumerator() { }

		private override void System.Collections.Generic.ICollection<TKey>.Add(TKey item) { }

		private override void System.Collections.Generic.ICollection<TKey>.Clear() { }

		private override bool System.Collections.Generic.ICollection<TKey>.get_IsReadOnly() { }

		private override bool System.Collections.Generic.ICollection<TKey>.Remove(TKey item) { }

		private override IEnumerator<TKey> System.Collections.Generic.IEnumerable<TKey>.GetEnumerator() { }

		private override TKey System.Collections.Generic.IList<TKey>.get_Item(int index) { }

		private override int System.Collections.Generic.IList<TKey>.IndexOf(TKey item) { }

		private override void System.Collections.Generic.IList<TKey>.Insert(int index, TKey item) { }

		private override void System.Collections.Generic.IList<TKey>.RemoveAt(int index) { }

		private override void System.Collections.Generic.IList<TKey>.set_Item(int index, TKey value) { }

		private override TKey System.Collections.Generic.IReadOnlyList<TKey>.get_Item(int index) { }

		private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

		private override bool System.Collections.ICollection.get_IsSynchronized() { }

		private override object System.Collections.ICollection.get_SyncRoot() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private override int System.Collections.IList.Add(object value) { }

		private override void System.Collections.IList.Clear() { }

		private override bool System.Collections.IList.Contains(object value) { }

		private override bool System.Collections.IList.get_IsFixedSize() { }

		private override bool System.Collections.IList.get_IsReadOnly() { }

		private override object System.Collections.IList.get_Item(int index) { }

		private override int System.Collections.IList.IndexOf(object value) { }

		private override void System.Collections.IList.Insert(int index, object value) { }

		private override void System.Collections.IList.Remove(object value) { }

		private override void System.Collections.IList.RemoveAt(int index) { }

		private override void System.Collections.IList.set_Item(int index, object value) { }

	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(ICollectionDebugView`1))]
	internal sealed class ValueCollection : IList<TValue>, ICollection<TValue>, IEnumerable<TValue>, IEnumerable, IReadOnlyList<TValue>, IReadOnlyCollection<TValue>, IList, ICollection
	{
		internal struct Enumerator : IEnumerator<TValue>, IEnumerator, IDisposable
		{
			private Enumerator<TKey, TValue> _enumerator; //Field offset: 0x0

			public override TValue Current
			{
				 get { } //Length: 87
			}

			private override object System.Collections.IEnumerator.Current
			{
				private get { } //Length: 116
			}

			internal Enumerator(OrderedDictionary<TKey, TValue> dictionary) { }

			public override TValue get_Current() { }

			public override bool MoveNext() { }

			private override object System.Collections.IEnumerator.get_Current() { }

			private override void System.Collections.IEnumerator.Reset() { }

			[IsReadOnly]
			private override void System.IDisposable.Dispose() { }

		}

		private readonly OrderedDictionary<TKey, TValue> _dictionary; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 165
		}

		private override bool System.Collections.Generic.ICollection<TValue>.IsReadOnly
		{
			private get { } //Length: 3
		}

		private override TValue System.Collections.Generic.IList<TValue>.Item
		{
			private get { } //Length: 59
			private set { } //Length: 57
		}

		private override TValue System.Collections.Generic.IReadOnlyList<TValue>.Item
		{
			private get { } //Length: 59
		}

		private override bool System.Collections.ICollection.IsSynchronized
		{
			private get { } //Length: 3
		}

		private override object System.Collections.ICollection.SyncRoot
		{
			private get { } //Length: 73
		}

		private override bool System.Collections.IList.IsFixedSize
		{
			private get { } //Length: 3
		}

		private override bool System.Collections.IList.IsReadOnly
		{
			private get { } //Length: 3
		}

		private override object System.Collections.IList.Item
		{
			private get { } //Length: 59
			private set { } //Length: 57
		}

		internal ValueCollection(OrderedDictionary<TKey, TValue> dictionary) { }

		public override void CopyTo(TValue[] array, int arrayIndex) { }

		public override int get_Count() { }

		public Enumerator<TKey, TValue> GetEnumerator() { }

		private override void System.Collections.Generic.ICollection<TValue>.Add(TValue item) { }

		private override void System.Collections.Generic.ICollection<TValue>.Clear() { }

		private override bool System.Collections.Generic.ICollection<TValue>.Contains(TValue item) { }

		private override bool System.Collections.Generic.ICollection<TValue>.get_IsReadOnly() { }

		private override bool System.Collections.Generic.ICollection<TValue>.Remove(TValue item) { }

		private override IEnumerator<TValue> System.Collections.Generic.IEnumerable<TValue>.GetEnumerator() { }

		private override TValue System.Collections.Generic.IList<TValue>.get_Item(int index) { }

		private override int System.Collections.Generic.IList<TValue>.IndexOf(TValue item) { }

		private override void System.Collections.Generic.IList<TValue>.Insert(int index, TValue item) { }

		private override void System.Collections.Generic.IList<TValue>.RemoveAt(int index) { }

		private override void System.Collections.Generic.IList<TValue>.set_Item(int index, TValue value) { }

		private override TValue System.Collections.Generic.IReadOnlyList<TValue>.get_Item(int index) { }

		private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

		private override bool System.Collections.ICollection.get_IsSynchronized() { }

		private override object System.Collections.ICollection.get_SyncRoot() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private override int System.Collections.IList.Add(object value) { }

		private override void System.Collections.IList.Clear() { }

		private override bool System.Collections.IList.Contains(object value) { }

		private override bool System.Collections.IList.get_IsFixedSize() { }

		private override bool System.Collections.IList.get_IsReadOnly() { }

		private override object System.Collections.IList.get_Item(int index) { }

		private override int System.Collections.IList.IndexOf(object value) { }

		private override void System.Collections.IList.Insert(int index, object value) { }

		private override void System.Collections.IList.Remove(object value) { }

		private override void System.Collections.IList.RemoveAt(int index) { }

		private override void System.Collections.IList.set_Item(int index, object value) { }

	}

	private IEqualityComparer<TKey> _comparer; //Field offset: 0x0
	private Int32[] _buckets; //Field offset: 0x0
	private Entry<TKey, TValue>[] _entries; //Field offset: 0x0
	private int _count; //Field offset: 0x0
	private int _version; //Field offset: 0x0
	private ulong _fastModMultiplier; //Field offset: 0x0
	[CompilerGenerated]
	private KeyCollection<TKey, TValue> <Keys>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ValueCollection<TKey, TValue> <Values>k__BackingField; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 4
	}

	public override TValue Item
	{
		 get { } //Length: 99
		 set { } //Length: 167
	}

	public KeyCollection<TKey, TValue> Keys
	{
		 get { } //Length: 134
	}

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly
	{
		private get { } //Length: 3
	}

	private override ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.Keys
	{
		private get { } //Length: 20
	}

	private override ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.Values
	{
		private get { } //Length: 20
	}

	private override KeyValuePair<TKey, TValue> System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Item
	{
		private get { } //Length: 167
		private set { } //Length: 44
	}

	private override IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Keys
	{
		private get { } //Length: 20
	}

	private override IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Values
	{
		private get { } //Length: 20
	}

	private override KeyValuePair<TKey, TValue> System.Collections.Generic.IReadOnlyList<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Item
	{
		private get { } //Length: 167
	}

	private override bool System.Collections.ICollection.IsSynchronized
	{
		private get { } //Length: 3
	}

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

	private override object System.Collections.IDictionary.Item
	{
		private get { } //Length: 270
		private set { } //Length: 842
	}

	private override ICollection System.Collections.IDictionary.Keys
	{
		private get { } //Length: 20
	}

	private override ICollection System.Collections.IDictionary.Values
	{
		private get { } //Length: 20
	}

	private override bool System.Collections.IList.IsFixedSize
	{
		private get { } //Length: 3
	}

	private override bool System.Collections.IList.IsReadOnly
	{
		private get { } //Length: 3
	}

	private override object System.Collections.IList.Item
	{
		private get { } //Length: 195
		private set { } //Length: 454
	}

	public ValueCollection<TKey, TValue> Values
	{
		 get { } //Length: 134
	}

	public OrderedDictionary`2(int capacity, IEqualityComparer<TKey> comparer) { }

	public override void Add(TKey key, TValue value) { }

	public override void Clear() { }

	public override bool ContainsKey(TKey key) { }

	public bool ContainsValue(TValue value) { }

	[MemberNotNull("_buckets")]
	[MemberNotNull("_entries")]
	private void EnsureBucketsAndEntriesInitialized(int capacity) { }

	public override int get_Count() { }

	public override TValue get_Item(TKey key) { }

	public KeyCollection<TKey, TValue> get_Keys() { }

	public ValueCollection<TKey, TValue> get_Values() { }

	public KeyValuePair<TKey, TValue> GetAt(int index) { }

	private int GetBucket(uint hashCode) { }

	public Enumerator<TKey, TValue> GetEnumerator() { }

	private int IndexOf(TKey key, ref uint outHashCode, ref uint outCollisionCount) { }

	public int IndexOf(TKey key) { }

	public void Insert(int index, TKey key, TValue value) { }

	private void PushEntryIntoBucket(ref Entry<TKey, TValue> entry, int entryIndex) { }

	private void RehashIfNecessary(uint collisionCount, Entry<TKey, TValue>[] entries) { }

	public bool Remove(TKey key, out TValue value) { }

	public override bool Remove(TKey key) { }

	public override void RemoveAt(int index) { }

	private void RemoveEntryFromBucket(int entryIndex) { }

	[MemberNotNull("_buckets")]
	[MemberNotNull("_entries")]
	private void Resize(int newSize, bool forceNewHashCodes = false) { }

	public override void set_Item(TKey key, TValue value) { }

	public void SetAt(int index, TKey key, TValue value) { }

	public void SetAt(int index, TValue value) { }

	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(KeyValuePair<TKey, TValue> item) { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(KeyValuePair<TKey, TValue> item) { }

	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly() { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(KeyValuePair<TKey, TValue> item) { }

	private override ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys() { }

	private override ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.get_Values() { }

	private override IEnumerator<KeyValuePair`2<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }

	private override KeyValuePair<TKey, TValue> System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_Item(int index) { }

	private override int System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IndexOf(KeyValuePair<TKey, TValue> item) { }

	private override void System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Insert(int index, KeyValuePair<TKey, TValue> item) { }

	private override void System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<TKey,TValue>>.set_Item(int index, KeyValuePair<TKey, TValue> value) { }

	private override IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys() { }

	private override IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values() { }

	private override KeyValuePair<TKey, TValue> System.Collections.Generic.IReadOnlyList<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_Item(int index) { }

	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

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

	private override int System.Collections.IList.Add(object value) { }

	private override bool System.Collections.IList.Contains(object value) { }

	private override bool System.Collections.IList.get_IsFixedSize() { }

	private override bool System.Collections.IList.get_IsReadOnly() { }

	private override object System.Collections.IList.get_Item(int index) { }

	private override int System.Collections.IList.IndexOf(object value) { }

	private override void System.Collections.IList.Insert(int index, object value) { }

	private override void System.Collections.IList.Remove(object value) { }

	private override void System.Collections.IList.set_Item(int index, object value) { }

	public bool TryAdd(TKey key, TValue value, out int index) { }

	public bool TryGetValue(TKey key, out TValue value, out int index) { }

	public override bool TryGetValue(TKey key, out TValue value) { }

	private bool TryInsert(int index, TKey key, TValue value, InsertionBehavior behavior, out int keyIndex) { }

	private void UpdateBucketIndex(int entryIndex, int shiftAmount) { }

}

