namespace Framework.Core.Collections;

[Nullable(0)]
[NullableContext(1)]
public abstract class ReadOnly
{
	[DefaultMember("Item")]
	[Nullable(0)]
	internal class Dictionary : IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<TKey, TValue>>
	{
		private readonly Dictionary<TKey, TValue> _dictionary; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 42
		}

		public override TValue Item
		{
			 get { } //Length: 42
		}

		public KeyCollection<TKey, TValue> Keys
		{
			 get { } //Length: 42
		}

		private override IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Keys
		{
			private get { } //Length: 57
		}

		private override IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Values
		{
			private get { } //Length: 60
		}

		public ValueCollection<TKey, TValue> Values
		{
			 get { } //Length: 45
		}

		public Dictionary`2(Dictionary<TKey, TValue> dictionary) { }

		public override bool ContainsKey(TKey key) { }

		public override int get_Count() { }

		public override TValue get_Item(TKey key) { }

		public KeyCollection<TKey, TValue> get_Keys() { }

		public ValueCollection<TKey, TValue> get_Values() { }

		public Enumerator<TKey, TValue> GetEnumerator() { }

		private override IEnumerator<KeyValuePair`2<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }

		private override IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys() { }

		private override IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		public override bool TryGetValue(TKey key, out TValue value) { }

	}

	[Nullable(0)]
	internal class HashSet : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
	{
		private readonly HashSet<T> _hashSet; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 26
		}

		public HashSet`1(HashSet<T> hashSet) { }

		public bool Contains(T item) { }

		public override int get_Count() { }

		public Enumerator<T> GetEnumerator() { }

		private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	[DefaultMember("Item")]
	[Nullable(0)]
	internal class List : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>
	{
		private readonly List<T> _list; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 26
		}

		public override T Item
		{
			 get { } //Length: 65
		}

		public List`1(List<T> list) { }

		public override int get_Count() { }

		public override T get_Item(int index) { }

		public Enumerator<T> GetEnumerator() { }

		private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}


	protected ReadOnly() { }

}

