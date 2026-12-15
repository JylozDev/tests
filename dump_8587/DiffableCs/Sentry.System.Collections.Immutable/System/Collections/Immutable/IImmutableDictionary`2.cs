namespace System.Collections.Immutable;

[NullableContext(1)]
internal interface IImmutableDictionary : IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<TKey, TValue>>
{

	public IImmutableDictionary<TKey, TValue> Add(TKey key, TValue value) { }

	public IImmutableDictionary<TKey, TValue> AddRange(IEnumerable<KeyValuePair`2<TKey, TValue>> pairs) { }

	public IImmutableDictionary<TKey, TValue> Clear() { }

	public bool Contains(KeyValuePair<TKey, TValue> pair) { }

	public IImmutableDictionary<TKey, TValue> Remove(TKey key) { }

	public IImmutableDictionary<TKey, TValue> RemoveRange(IEnumerable<TKey> keys) { }

	public IImmutableDictionary<TKey, TValue> SetItem(TKey key, TValue value) { }

	public IImmutableDictionary<TKey, TValue> SetItems(IEnumerable<KeyValuePair`2<TKey, TValue>> items) { }

	public bool TryGetKey(TKey equalKey, out TKey actualKey) { }

}

