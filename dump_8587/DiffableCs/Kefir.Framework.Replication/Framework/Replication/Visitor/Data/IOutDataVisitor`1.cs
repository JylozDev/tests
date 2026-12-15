namespace Framework.Replication.Visitor.Data;

[NullableContext(1)]
public interface IOutDataVisitor
{

	public TOut Visit(IPrimitiveDataProvider dataProvider) { }

	public TOut Visit(ICompositeDataProvider<T> dataProvider) { }

	public TOut Visit(IDictionaryDataProvider<TKey, TValue> dataProvider) { }

	public TOut Visit(ISetDataProvider<T> dataProvider) { }

	public TOut Visit(IListDataProvider<T> dataProvider) { }

}

