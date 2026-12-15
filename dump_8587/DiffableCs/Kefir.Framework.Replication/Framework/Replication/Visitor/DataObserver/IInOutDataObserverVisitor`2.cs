namespace Framework.Replication.Visitor.DataObserver;

[NullableContext(1)]
public interface IInOutDataObserverVisitor
{

	public TOut Visit(IPrimitiveDataProvider dataProvider, TIn arg) { }

	public TOut Visit(ICompositeDataObserverProvider dataProvider, TIn arg) { }

	public TOut Visit(IDictionaryDataObserverProvider<T> dataProvider, TIn arg) { }

	public TOut Visit(ISetDataObserverProvider<T> dataProvider, TIn arg) { }

	public TOut Visit(IListDataObserverProvider dataProvider, TIn arg) { }

}

