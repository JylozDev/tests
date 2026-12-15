namespace Framework.Replication.Data.ReferenceMap;

public interface IReferenceMapData : IData, IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<TKey, TValue>>
{

}

