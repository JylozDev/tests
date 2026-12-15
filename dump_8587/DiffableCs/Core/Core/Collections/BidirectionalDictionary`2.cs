namespace Core.Collections;

public class BidirectionalDictionary
{
	private readonly Dictionary<TKey, TValue> _forward; //Field offset: 0x0
	private readonly Dictionary<TValue, TKey> _reversed; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 42
	}

	public IEnumerable<TKey> Keys
	{
		 get { } //Length: 42
	}

	public IEnumerable<TValue> Values
	{
		 get { } //Length: 42
	}

	public BidirectionalDictionary`2() { }

	public void Add(TKey key, TValue value) { }

	public void Clear() { }

	public int get_Count() { }

	public IEnumerable<TKey> get_Keys() { }

	public IEnumerable<TValue> get_Values() { }

	public bool Remove(TKey key) { }

	public bool Remove(TValue value) { }

	public bool TryGetValue(TKey key, out TValue value) { }

	public bool TryGetValue(TValue value, out TKey key) { }

}

