namespace Models.Utils.TimeCache;

public class TimeCache : ITimeCache<T>
{
	private class CacheItem
	{
		[CompilerGenerated]
		private readonly long <Ts>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly TItem <Item>k__BackingField; //Field offset: 0x0

		public TItem Item
		{
			[CompilerGenerated]
			 get { } //Length: 4
		}

		public long Ts
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public CacheItem`1(long ts, TItem item) { }

		[CompilerGenerated]
		public TItem get_Item() { }

		[CompilerGenerated]
		public long get_Ts() { }

	}

	private readonly long _time; //Field offset: 0x0
	private readonly LinkedList<CacheItem`1<T, T>> _cache; //Field offset: 0x0
	private readonly Dictionary<T, LinkedListNode`1<CacheItem`1<T, T>>> _nodes; //Field offset: 0x0

	public TimeCache`1(long time) { }

	public override void Add(long now, T item) { }

	public override void Remove(T item) { }

	public override bool TryGetItemToRemove(long now, out T item) { }

}

