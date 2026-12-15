namespace Models.Utils.Collections;

[DefaultMember("Item")]
public class ReadOnlyDictionaryNonAlloc
{
	private readonly Dictionary<TKey, TValue> _dictionary; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 42
	}

	public TValue Item
	{
		 get { } //Length: 42
	}

	public KeyCollection<TKey, TValue> Keys
	{
		 get { } //Length: 42
	}

	public ValueCollection<TKey, TValue> Values
	{
		 get { } //Length: 42
	}

	public ReadOnlyDictionaryNonAlloc`2(Dictionary<TKey, TValue> dictionary) { }

	public bool ContainsKey(TKey key) { }

	public int get_Count() { }

	public TValue get_Item(TKey key) { }

	public KeyCollection<TKey, TValue> get_Keys() { }

	public ValueCollection<TKey, TValue> get_Values() { }

	public Enumerator<TKey, TValue> GetEnumerator() { }

	public bool TryGetValue(TKey key, out TValue value) { }

}

