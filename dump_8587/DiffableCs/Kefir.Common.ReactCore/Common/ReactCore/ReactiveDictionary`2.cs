namespace Common.ReactCore;

[DefaultMember("Item")]
public class ReactiveDictionary : IReactiveDictionary<TKey, TValue>, IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<TKey, TValue>>, IDictionary<TKey, TValue>, ICollection<KeyValuePair`2<TKey, TValue>>
{
	private readonly Trigger<TKey, TValue> _added; //Field offset: 0x0
	private readonly Trigger<TKey, TValue> _removed; //Field offset: 0x0
	private readonly Dictionary<TKey, TValue> _dictionary; //Field offset: 0x0

	public override ITrigger<TKey, TValue> Added
	{
		 get { } //Length: 5
	}

	public override int Count
	{
		 get { } //Length: 46
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 3
	}

	public override TValue Item
	{
		 get { } //Length: 306
		 set { } //Length: 491
	}

	public KeyCollection<TKey, TValue> Keys
	{
		 get { } //Length: 46
	}

	public override ITrigger<TKey, TValue> Removed
	{
		 get { } //Length: 5
	}

	private override ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.Keys
	{
		private get { } //Length: 27
	}

	private override ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.Values
	{
		private get { } //Length: 27
	}

	private override IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Keys
	{
		private get { } //Length: 27
	}

	private override IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Values
	{
		private get { } //Length: 27
	}

	public ValueCollection<TKey, TValue> Values
	{
		 get { } //Length: 46
	}

	public ReactiveDictionary`2() { }

	public override void Add(TKey key, TValue value) { }

	public override void Add(KeyValuePair<TKey, TValue> item) { }

	public override void Clear() { }

	public override bool ContainsKey(TKey key) { }

	public override ITrigger<TKey, TValue> get_Added() { }

	public override int get_Count() { }

	public override bool get_IsReadOnly() { }

	public override TValue get_Item(TKey key) { }

	public KeyCollection<TKey, TValue> get_Keys() { }

	public override ITrigger<TKey, TValue> get_Removed() { }

	public ValueCollection<TKey, TValue> get_Values() { }

	public override IEnumerator<KeyValuePair`2<TKey, TValue>> GetEnumerator() { }

	public override bool Remove(KeyValuePair<TKey, TValue> item) { }

	public override bool Remove(TKey key) { }

	public override void set_Item(TKey key, TValue value) { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(KeyValuePair<TKey, TValue> item) { }

	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) { }

	private override ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys() { }

	private override ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.get_Values() { }

	private override IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys() { }

	private override IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryAdd(TKey key, TValue value) { }

	public override bool TryGetValue(TKey key, out TValue value) { }

}

