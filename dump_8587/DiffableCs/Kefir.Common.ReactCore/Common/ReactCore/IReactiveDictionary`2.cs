namespace Common.ReactCore;

public interface IReactiveDictionary : IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<TKey, TValue>>, IDictionary<TKey, TValue>, ICollection<KeyValuePair`2<TKey, TValue>>
{

	public ITrigger<TKey, TValue> Added
	{
		 get { } //Length: 0
	}

	public ITrigger<TKey, TValue> Removed
	{
		 get { } //Length: 0
	}

	public ITrigger<TKey, TValue> get_Added() { }

	public ITrigger<TKey, TValue> get_Removed() { }

}

