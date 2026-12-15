namespace Models.Models.DualDictionary;

public class DualDictionaryModel : IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable
{
	private readonly Dictionary<TKey, TValue> _keyToValue; //Field offset: 0x0
	private readonly Dictionary<TValue, TKey> _valueToKey; //Field offset: 0x0

	public KeyCollection<TKey, TValue> Keys
	{
		 get { } //Length: 42
	}

	public KeyCollection<TValue, TKey> Values
	{
		 get { } //Length: 42
	}

	public DualDictionaryModel`2() { }

	public void Add(TKey key, TValue value) { }

	public void Clear() { }

	public bool ContainsKey(TKey key) { }

	public bool ContainsValue(TValue value) { }

	public KeyCollection<TKey, TValue> get_Keys() { }

	public KeyCollection<TValue, TKey> get_Values() { }

	public Enumerator<TKey, TValue> GetEnumerator() { }

	public TKey GetKey(TValue value) { }

	public TValue GetValue(TKey key) { }

	public bool RemoveKey(TKey key) { }

	public bool RemoveValue(TValue value) { }

	public void ReplaceKey(TKey oldKey, TKey newKey) { }

	public void ReplaceValue(TValue oldValue, TValue newValue) { }

	private override IEnumerator<KeyValuePair`2<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryGetKey(TValue value, out TKey key) { }

	public bool TryGetValue(TKey key, out TValue value) { }

	public void UpdateKey(TKey key, TValue value) { }

	public void UpdateValue(TValue value, TKey key) { }

}

