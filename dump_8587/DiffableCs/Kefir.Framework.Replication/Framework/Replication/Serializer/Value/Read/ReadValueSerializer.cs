namespace Framework.Replication.Serializer.Value.Read;

[Nullable(0)]
[NullableContext(1)]
public class ReadValueSerializer : IInOutDataVisitor<IValue, Boolean>, IReadValueSerializer
{

	public ReadValueSerializer() { }

	private override bool Framework.Replication.Visitor.Data.IInOutDataVisitor<Framework.Value.Values.IValue,System.Boolean>.Visit(IPrimitiveDataProvider dataProvider, IValue value) { }

	private override bool Framework.Replication.Visitor.Data.IInOutDataVisitor<Framework.Value.Values.IValue,System.Boolean>.Visit(ICompositeDataProvider<T> dataProvider, IValue value) { }

	private override bool Framework.Replication.Visitor.Data.IInOutDataVisitor<Framework.Value.Values.IValue,System.Boolean>.Visit(IDictionaryDataProvider<TKey, TValue> dataProvider, IValue value) { }

	private override bool Framework.Replication.Visitor.Data.IInOutDataVisitor<Framework.Value.Values.IValue,System.Boolean>.Visit(ISetDataProvider<T> dataProvider, IValue value) { }

	private override bool Framework.Replication.Visitor.Data.IInOutDataVisitor<Framework.Value.Values.IValue,System.Boolean>.Visit(IListDataProvider<T> dataProvider, IValue value) { }

	public override bool Read(IData data, IValue value) { }

}

