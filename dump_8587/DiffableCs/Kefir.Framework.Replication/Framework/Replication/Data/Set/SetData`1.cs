namespace Framework.Replication.Data.Set;

[Nullable(0)]
[NullableContext(1)]
public class SetData : ISetData<T>, IData, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable, ISetDataProvider<T>
{
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private SetDataProviderAddedHandler<T> Added; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private SetDataProviderRemovedHandler<T> Removed; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(2)]
	private SetDataProviderClearingHandler Clearing; //Field offset: 0x0
	private readonly int _capacity; //Field offset: 0x0
	private readonly IPrimitiveSerializer<T> _serializer; //Field offset: 0x0
	private readonly HashSet<T> _items; //Field offset: 0x0

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private event SetDataProviderAddedHandler<T> Added
	{
		[CompilerGenerated]
		private add { } //Length: 192
		[CompilerGenerated]
		private remove { } //Length: 192
	}

	[Nullable(2)]
	private event SetDataProviderClearingHandler Clearing
	{
		[CompilerGenerated]
		[NullableContext(2)]
		private add { } //Length: 158
		[CompilerGenerated]
		[NullableContext(2)]
		private remove { } //Length: 158
	}

	private override event SetDataProviderAddedHandler<T> Framework.Replication.Provider.Data.ISetDataProvider<T>.Added
	{
		private add { } //Length: 208
		private remove { } //Length: 208
	}

	private override event SetDataProviderClearingHandler Framework.Replication.Provider.Data.ISetDataProvider<T>.Clearing
	{
		private add { } //Length: 158
		private remove { } //Length: 158
	}

	private override event SetDataProviderRemovedHandler<T> Framework.Replication.Provider.Data.ISetDataProvider<T>.Removed
	{
		private add { } //Length: 208
		private remove { } //Length: 208
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private event SetDataProviderRemovedHandler<T> Removed
	{
		[CompilerGenerated]
		private add { } //Length: 192
		[CompilerGenerated]
		private remove { } //Length: 192
	}

	public override int Count
	{
		 get { } //Length: 26
	}

	private override int Framework.Replication.Provider.Data.ISetDataProvider<T>.Capacity
	{
		private get { } //Length: 4
	}

	private override IPrimitiveSerializer<T> Framework.Replication.Provider.Data.ISetDataProvider<T>.Serializer
	{
		private get { } //Length: 5
	}

	public SetData`1(int capacity, IPrimitiveSerializer<T> serializer) { }

	public override bool Add(T item) { }

	[CompilerGenerated]
	private void add_Added(SetDataProviderAddedHandler<T> value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	private void add_Clearing(SetDataProviderClearingHandler value) { }

	[CompilerGenerated]
	private void add_Removed(SetDataProviderRemovedHandler<T> value) { }

	public override void Clear() { }

	public override bool Contains(T item) { }

	private override void Framework.Replication.Provider.Data.ISetDataProvider<T>.add_Added(SetDataProviderAddedHandler<T> value) { }

	private override void Framework.Replication.Provider.Data.ISetDataProvider<T>.add_Clearing(SetDataProviderClearingHandler value) { }

	private override void Framework.Replication.Provider.Data.ISetDataProvider<T>.add_Removed(SetDataProviderRemovedHandler<T> value) { }

	private override int Framework.Replication.Provider.Data.ISetDataProvider<T>.get_Capacity() { }

	private override IPrimitiveSerializer<T> Framework.Replication.Provider.Data.ISetDataProvider<T>.get_Serializer() { }

	private override void Framework.Replication.Provider.Data.ISetDataProvider<T>.remove_Added(SetDataProviderAddedHandler<T> value) { }

	private override void Framework.Replication.Provider.Data.ISetDataProvider<T>.remove_Clearing(SetDataProviderClearingHandler value) { }

	private override void Framework.Replication.Provider.Data.ISetDataProvider<T>.remove_Removed(SetDataProviderRemovedHandler<T> value) { }

	public override int get_Count() { }

	public override Enumerator<T> GetEnumerator() { }

	public override bool Remove(T item) { }

	[CompilerGenerated]
	private void remove_Added(SetDataProviderAddedHandler<T> value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	private void remove_Clearing(SetDataProviderClearingHandler value) { }

	[CompilerGenerated]
	private void remove_Removed(SetDataProviderRemovedHandler<T> value) { }

	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override TOut Visit(IInOutDataVisitor<TIn, TOut> visitor, TIn arg) { }

	public override void Visit(IInDataVisitor<TIn> visitor, TIn arg) { }

	public override TOut Visit(IOutDataVisitor<TOut> visitor) { }

}

