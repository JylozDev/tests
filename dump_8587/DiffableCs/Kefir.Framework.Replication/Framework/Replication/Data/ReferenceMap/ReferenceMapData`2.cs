namespace Framework.Replication.Data.ReferenceMap;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public class ReferenceMapData : IReferenceMapData<TKey, TValue>, IData, IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<TKey, TValue>>, ICompositeDataProvider<TValue>
{
	private readonly List<String> _keys; //Field offset: 0x0
	private readonly List<TValue> _items; //Field offset: 0x0
	private readonly IEnum<TKey> _enum; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 70
	}

	private override TValue Framework.Replication.Provider.Data.ICompositeDataProvider<TValue>.Item
	{
		private get { } //Length: 45
	}

	public override TValue Item
	{
		 get { } //Length: 131
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0, 1})]
	public Enumerable<TKey, EnumEnumerator`1<TKey>> Keys
	{
		 get { } //Length: 94
	}

	private override IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Keys
	{
		private get { } //Length: 5
	}

	private override IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Values
	{
		private get { } //Length: 5
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0, 1})]
	public Enumerable<TValue, Enumerator<TValue>> Values
	{
		 get { } //Length: 89
	}

	public ReferenceMapData`2(IEnum<TKey> enum, Func<TKey, TValue> build) { }

	private bool ContainsIndex(int index) { }

	public override bool ContainsKey(TKey key) { }

	private override TValue Framework.Replication.Provider.Data.ICompositeDataProvider<TValue>.get_Item(int index) { }

	private override string Framework.Replication.Provider.Data.ICompositeDataProvider<TValue>.GetKey(int index) { }

	public override int get_Count() { }

	public override TValue get_Item(TKey key) { }

	public Enumerable<TKey, EnumEnumerator`1<TKey>> get_Keys() { }

	public Enumerable<TValue, Enumerator<TValue>> get_Values() { }

	public ReferenceMapDataEnumerator<TKey, TValue> GetEnumerator() { }

	private override IEnumerator<KeyValuePair`2<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }

	private override IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys() { }

	private override IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override bool TryGetValue(TKey key, out TValue value) { }

	public override void Visit(IInDataVisitor<TIn> visitor, TIn arg) { }

	public override TOut Visit(IOutDataVisitor<TOut> visitor) { }

	public override TOut Visit(IInOutDataVisitor<TIn, TOut> visitor, TIn arg) { }

}

