namespace Framework.Replication.Visitor.DataObserver;

[NullableContext(1)]
public interface IOutDataObserverVisitor
{

	public TOut Visit(IPrimitiveDataProvider dataProvider) { }

	public TOut Visit(ICompositeDataObserverProvider dataProvider) { }

	public TOut Visit(IDictionaryDataObserverProvider<T> dataProvider) { }

	public TOut Visit(ISetDataObserverProvider<T> dataProvider) { }

	public TOut Visit(IListDataObserverProvider dataProvider) { }

}

