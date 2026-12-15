namespace Framework.Replication.Visitor.Data;

[NullableContext(1)]
public interface IInOutDataVisitor
{

	public TOut Visit(IPrimitiveDataProvider dataProvider, TIn arg) { }

	public TOut Visit(ICompositeDataProvider<T> dataProvider, TIn arg) { }

	public TOut Visit(IDictionaryDataProvider<TKey, TValue> dataProvider, TIn arg) { }

	public TOut Visit(ISetDataProvider<T> dataProvider, TIn arg) { }

	public TOut Visit(IListDataProvider<T> dataProvider, TIn arg) { }

}

