namespace Framework.Replication.Data.Dictionary;

public interface IDictionaryData : IData, IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<TKey, TValue>>
{

	[NullableContext(1)]
	public TValue Add(TKey key) { }

	public void Clear() { }

	[NullableContext(1)]
	public bool Remove(TKey key) { }

}

