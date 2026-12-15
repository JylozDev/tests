namespace Framework.Replication.Visitor.Data;

[NullableContext(1)]
public interface IInDataVisitor
{

	public void Visit(IPrimitiveDataProvider dataProvider, TIn arg) { }

	public void Visit(ICompositeDataProvider<T> dataProvider, TIn arg) { }

	public void Visit(IDictionaryDataProvider<TKey, TValue> dataProvider, TIn arg) { }

	public void Visit(ISetDataProvider<T> dataProvider, TIn arg) { }

	public void Visit(IListDataProvider<T> dataProvider, TIn arg) { }

}

