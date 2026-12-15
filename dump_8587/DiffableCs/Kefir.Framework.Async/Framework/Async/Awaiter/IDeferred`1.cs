namespace Framework.Async.Awaiter;

[NullableContext(1)]
public interface IDeferred
{

	public void Complete(T result) { }

	public void ThrowException(Exception exception) { }

}

