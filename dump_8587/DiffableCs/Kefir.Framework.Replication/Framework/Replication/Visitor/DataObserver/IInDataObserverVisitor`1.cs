namespace Framework.Replication.Visitor.DataObserver;

[NullableContext(1)]
public interface IInDataObserverVisitor
{

	public void Visit(IPrimitiveDataProvider dataProvider, TIn arg) { }

	public void Visit(ICompositeDataObserverProvider dataProvider, TIn arg) { }

	public void Visit(IDictionaryDataObserverProvider<T> dataProvider, TIn arg) { }

	public void Visit(ISetDataObserverProvider<T> dataProvider, TIn arg) { }

	public void Visit(IListDataObserverProvider dataProvider, TIn arg) { }

}

