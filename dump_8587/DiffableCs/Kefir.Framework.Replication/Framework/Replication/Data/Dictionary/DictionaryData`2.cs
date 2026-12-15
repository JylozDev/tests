namespace Framework.Replication.Data.Dictionary;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public class DictionaryData : IDictionaryData<TKey, TValue>, IData, IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<TKey, TValue>>, IDictionaryDataProvider<TKey, TValue>
{
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private DictionaryDataProviderAddedHandler<TKey, TValue> Added; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private DictionaryDataProviderRemovedHandler<TKey> Removed; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(2)]
	private DictionaryDataProviderClearedHandler Cleared; //Field offset: 0x0
	private readonly int _capacity; //Field offset: 0x0
	private readonly IPrimitiveSerializer<TKey> _keySerializer; //Field offset: 0x0
	private readonly Func<TKey, TValue> _build; //Field offset: 0x0
	private readonly Dictionary<TKey, TValue> _items; //Field offset: 0x0

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private event DictionaryDataProviderAddedHandler<TKey, TValue> Added
	{
		[CompilerGenerated]
		private add { } //Length: 192
		[CompilerGenerated]
		private remove { } //Length: 192
	}

	[Nullable(2)]
	private event DictionaryDataProviderClearedHandler Cleared
	{
		[CompilerGenerated]
		[NullableContext(2)]
		private add { } //Length: 158
		[CompilerGenerated]
		[NullableContext(2)]
		private remove { } //Length: 158
	}

	private override event DictionaryDataProviderAddedHandler<TKey, TValue> Framework.Replication.Provider.Data.IDictionaryDataProvider<TKey,TValue>.Added
	{
		private add { } //Length: 208
		private remove { } //Length: 208
	}

	private override event DictionaryDataProviderClearedHandler Framework.Replication.Provider.Data.IDictionaryDataProvider<TKey,TValue>.Cleared
	{
		private add { } //Length: 158
		private remove { } //Length: 158
	}

	private override event DictionaryDataProviderRemovedHandler<TKey> Framework.Replication.Provider.Data.IDictionaryDataProvider<TKey,TValue>.Removed
	{
		private add { } //Length: 208
		private remove { } //Length: 208
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private event DictionaryDataProviderRemovedHandler<TKey> Removed
	{
		[CompilerGenerated]
		private add { } //Length: 192
		[CompilerGenerated]
		private remove { } //Length: 192
	}

	public override int Count
	{
		 get { } //Length: 42
	}

	private override int Framework.Replication.Provider.Data.IDictionaryDataProvider<TKey,TValue>.Capacity
	{
		private get { } //Length: 4
	}

	private override IPrimitiveSerializer<TKey> Framework.Replication.Provider.Data.IDictionaryDataProvider<TKey,TValue>.KeySerializer
	{
		private get { } //Length: 5
	}

	public override TValue Item
	{
		 get { } //Length: 45
	}

	public override KeyCollection<TKey, TValue> Keys
	{
		 get { } //Length: 45
	}

	private override IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Keys
	{
		private get { } //Length: 63
	}

	private override IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Values
	{
		private get { } //Length: 63
	}

	public ValueCollection<TKey, TValue> Values
	{
		 get { } //Length: 45
	}

	public DictionaryData`2(int capacity, IPrimitiveSerializer<TKey> keySerializer, Func<TKey, TValue> build) { }

	public override TValue Add(TKey key) { }

	[CompilerGenerated]
	private void add_Added(DictionaryDataProviderAddedHandler<TKey, TValue> value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	private void add_Cleared(DictionaryDataProviderClearedHandler value) { }

	[CompilerGenerated]
	private void add_Removed(DictionaryDataProviderRemovedHandler<TKey> value) { }

	public override void Clear() { }

	public override bool ContainsKey(TKey key) { }

	private override void Framework.Replication.Provider.Data.IDictionaryDataProvider<TKey,TValue>.add_Added(DictionaryDataProviderAddedHandler<TKey, TValue> value) { }

	private override void Framework.Replication.Provider.Data.IDictionaryDataProvider<TKey,TValue>.add_Cleared(DictionaryDataProviderClearedHandler value) { }

	private override void Framework.Replication.Provider.Data.IDictionaryDataProvider<TKey,TValue>.add_Removed(DictionaryDataProviderRemovedHandler<TKey> value) { }

	private override int Framework.Replication.Provider.Data.IDictionaryDataProvider<TKey,TValue>.get_Capacity() { }

	private override IPrimitiveSerializer<TKey> Framework.Replication.Provider.Data.IDictionaryDataProvider<TKey,TValue>.get_KeySerializer() { }

	private override void Framework.Replication.Provider.Data.IDictionaryDataProvider<TKey,TValue>.remove_Added(DictionaryDataProviderAddedHandler<TKey, TValue> value) { }

	private override void Framework.Replication.Provider.Data.IDictionaryDataProvider<TKey,TValue>.remove_Cleared(DictionaryDataProviderClearedHandler value) { }

	private override void Framework.Replication.Provider.Data.IDictionaryDataProvider<TKey,TValue>.remove_Removed(DictionaryDataProviderRemovedHandler<TKey> value) { }

	public override int get_Count() { }

	public override TValue get_Item(TKey key) { }

	public override KeyCollection<TKey, TValue> get_Keys() { }

	public ValueCollection<TKey, TValue> get_Values() { }

	public override Enumerator<TKey, TValue> GetEnumerator() { }

	public override bool Remove(TKey key) { }

	[CompilerGenerated]
	private void remove_Added(DictionaryDataProviderAddedHandler<TKey, TValue> value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	private void remove_Cleared(DictionaryDataProviderClearedHandler value) { }

	[CompilerGenerated]
	private void remove_Removed(DictionaryDataProviderRemovedHandler<TKey> value) { }

	private override IEnumerator<KeyValuePair`2<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }

	private override IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys() { }

	private override IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override bool TryGetValue(TKey key, out TValue value) { }

	public override TOut Visit(IInOutDataVisitor<TIn, TOut> visitor, TIn arg) { }

	public override void Visit(IInDataVisitor<TIn> visitor, TIn arg) { }

	public override TOut Visit(IOutDataVisitor<TOut> visitor) { }

}

