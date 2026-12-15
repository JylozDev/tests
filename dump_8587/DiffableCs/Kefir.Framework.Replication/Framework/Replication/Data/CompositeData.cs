namespace Framework.Replication.Data;

[Nullable(0)]
[NullableContext(1)]
public class CompositeData : IData, ICompositeDataProvider<IData>
{
	private readonly List<String> _keys; //Field offset: 0x10
	private readonly List<IData> _items; //Field offset: 0x18

	private override int Framework.Replication.Provider.Data.ICompositeDataProvider<Framework.Replication.Data.IData>.Count
	{
		private get { } //Length: 60
	}

	private override IData Framework.Replication.Provider.Data.ICompositeDataProvider<Framework.Replication.Data.IData>.Item
	{
		private get { } //Length: 81
	}

	protected CompositeData() { }

	protected T Add(string key, T data) { }

	private override int Framework.Replication.Provider.Data.ICompositeDataProvider<Framework.Replication.Data.IData>.get_Count() { }

	private override IData Framework.Replication.Provider.Data.ICompositeDataProvider<Framework.Replication.Data.IData>.get_Item(int index) { }

	private override string Framework.Replication.Provider.Data.ICompositeDataProvider<Framework.Replication.Data.IData>.GetKey(int index) { }

	public override TOut Visit(IInOutDataVisitor<TIn, TOut> visitor, TIn arg) { }

	public override void Visit(IInDataVisitor<TIn> visitor, TIn arg) { }

	public override TOut Visit(IOutDataVisitor<TOut> visitor) { }

}

