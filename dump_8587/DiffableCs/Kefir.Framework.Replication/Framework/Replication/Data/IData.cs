namespace Framework.Replication.Data;

[NullableContext(1)]
public interface IData
{

	public TOut Visit(IInOutDataVisitor<TIn, TOut> visitor, TIn arg) { }

	public void Visit(IInDataVisitor<TIn> visitor, TIn arg) { }

	public TOut Visit(IOutDataVisitor<TOut> visitor) { }

}

