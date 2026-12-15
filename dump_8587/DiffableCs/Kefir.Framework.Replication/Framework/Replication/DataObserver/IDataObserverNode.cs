namespace Framework.Replication.DataObserver;

[NullableContext(1)]
public interface IDataObserverNode
{

	public int ChangeTick
	{
		 get { } //Length: 0
	}

	public int get_ChangeTick() { }

	public void Visit(IInDataObserverVisitor<TIn> visitor, TIn arg) { }

	public TOut Visit(IOutDataObserverVisitor<TOut> visitor) { }

	public TOut Visit(IInOutDataObserverVisitor<TIn, TOut> visitor, TIn arg) { }

}

