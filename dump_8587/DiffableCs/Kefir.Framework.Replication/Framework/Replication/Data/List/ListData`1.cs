namespace Framework.Replication.Data.List;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public class ListData : IListData<T>, IData, IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>, IListDataProvider<T>
{
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private ListDataProviderAddedHandler<T> Added; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(2)]
	private ListDataProviderRemovedHandler Removed; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(2)]
	private ListDataProviderClearedHandler Cleared; //Field offset: 0x0
	private readonly int _capacity; //Field offset: 0x0
	private readonly Func<T> _build; //Field offset: 0x0
	private readonly List<T> _collection; //Field offset: 0x0

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private event ListDataProviderAddedHandler<T> Added
	{
		[CompilerGenerated]
		private add { } //Length: 192
		[CompilerGenerated]
		private remove { } //Length: 192
	}

	[Nullable(2)]
	private event ListDataProviderClearedHandler Cleared
	{
		[CompilerGenerated]
		[NullableContext(2)]
		private add { } //Length: 158
		[CompilerGenerated]
		[NullableContext(2)]
		private remove { } //Length: 158
	}

	private override event ListDataProviderAddedHandler<T> Framework.Replication.Provider.Data.IListDataProvider<T>.Added
	{
		private add { } //Length: 208
		private remove { } //Length: 208
	}

	private override event ListDataProviderClearedHandler Framework.Replication.Provider.Data.IListDataProvider<T>.Cleared
	{
		private add { } //Length: 158
		private remove { } //Length: 158
	}

	private override event ListDataProviderRemovedHandler Framework.Replication.Provider.Data.IListDataProvider<T>.Removed
	{
		private add { } //Length: 158
		private remove { } //Length: 158
	}

	[Nullable(2)]
	private event ListDataProviderRemovedHandler Removed
	{
		[CompilerGenerated]
		[NullableContext(2)]
		private add { } //Length: 158
		[CompilerGenerated]
		[NullableContext(2)]
		private remove { } //Length: 158
	}

	public override int Count
	{
		 get { } //Length: 26
	}

	private override int Framework.Replication.Provider.Data.IListDataProvider<T>.Capacity
	{
		private get { } //Length: 4
	}

	public override T Item
	{
		 get { } //Length: 42
	}

	public ListData`1(int capacity, Func<T> build) { }

	public override T Add() { }

	[CompilerGenerated]
	private void add_Added(ListDataProviderAddedHandler<T> value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	private void add_Cleared(ListDataProviderClearedHandler value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	private void add_Removed(ListDataProviderRemovedHandler value) { }

	public override void Clear() { }

	public override bool Contains(T item) { }

	private override void Framework.Replication.Provider.Data.IListDataProvider<T>.add_Added(ListDataProviderAddedHandler<T> value) { }

	private override void Framework.Replication.Provider.Data.IListDataProvider<T>.add_Cleared(ListDataProviderClearedHandler value) { }

	private override void Framework.Replication.Provider.Data.IListDataProvider<T>.add_Removed(ListDataProviderRemovedHandler value) { }

	private override int Framework.Replication.Provider.Data.IListDataProvider<T>.get_Capacity() { }

	private override void Framework.Replication.Provider.Data.IListDataProvider<T>.remove_Added(ListDataProviderAddedHandler<T> value) { }

	private override void Framework.Replication.Provider.Data.IListDataProvider<T>.remove_Cleared(ListDataProviderClearedHandler value) { }

	private override void Framework.Replication.Provider.Data.IListDataProvider<T>.remove_Removed(ListDataProviderRemovedHandler value) { }

	private override void Framework.Replication.Provider.Data.IListDataProvider<T>.RemoveLast(int count) { }

	public override int get_Count() { }

	public override T get_Item(int index) { }

	public Enumerator<T> GetEnumerator() { }

	public override int IndexOf(T item) { }

	[CompilerGenerated]
	private void remove_Added(ListDataProviderAddedHandler<T> value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	private void remove_Cleared(ListDataProviderClearedHandler value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	private void remove_Removed(ListDataProviderRemovedHandler value) { }

	public override void RemoveLast() { }

	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override void Visit(IInDataVisitor<TIn> visitor, TIn arg) { }

	public override TOut Visit(IOutDataVisitor<TOut> visitor) { }

	public override TOut Visit(IInOutDataVisitor<TIn, TOut> visitor, TIn arg) { }

}

