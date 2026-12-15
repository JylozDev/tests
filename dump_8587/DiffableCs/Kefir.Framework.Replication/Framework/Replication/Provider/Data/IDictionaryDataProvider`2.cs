namespace Framework.Replication.Provider.Data;

[NullableContext(1)]
public interface IDictionaryDataProvider
{

	public event DictionaryDataProviderAddedHandler<TKey, TValue> Added
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event DictionaryDataProviderClearedHandler Cleared
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event DictionaryDataProviderRemovedHandler<TKey> Removed
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public int Capacity
	{
		 get { } //Length: 0
	}

	public int Count
	{
		 get { } //Length: 0
	}

	public KeyCollection<TKey, TValue> Keys
	{
		 get { } //Length: 0
	}

	public IPrimitiveSerializer<TKey> KeySerializer
	{
		 get { } //Length: 0
	}

	public TValue Add(TKey key) { }

	[CompilerGenerated]
	public void add_Added(DictionaryDataProviderAddedHandler<TKey, TValue> value) { }

	[CompilerGenerated]
	public void add_Cleared(DictionaryDataProviderClearedHandler value) { }

	[CompilerGenerated]
	public void add_Removed(DictionaryDataProviderRemovedHandler<TKey> value) { }

	public int get_Capacity() { }

	public int get_Count() { }

	public KeyCollection<TKey, TValue> get_Keys() { }

	public IPrimitiveSerializer<TKey> get_KeySerializer() { }

	public Enumerator<TKey, TValue> GetEnumerator() { }

	public bool Remove(TKey key) { }

	[CompilerGenerated]
	public void remove_Added(DictionaryDataProviderAddedHandler<TKey, TValue> value) { }

	[CompilerGenerated]
	public void remove_Cleared(DictionaryDataProviderClearedHandler value) { }

	[CompilerGenerated]
	public void remove_Removed(DictionaryDataProviderRemovedHandler<TKey> value) { }

	public bool TryGetValue(TKey key, out TValue value) { }

}

