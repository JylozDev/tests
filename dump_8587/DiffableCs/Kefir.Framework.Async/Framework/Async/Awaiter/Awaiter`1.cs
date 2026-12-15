namespace Framework.Async.Awaiter;

[Nullable(0)]
[NullableContext(1)]
public class Awaiter : IAwaiter<T>, INotifyCompletion, IDeferred<T>
{
	[Nullable(2)]
	private Action _continuation; //Field offset: 0x0
	private bool _isCompleted; //Field offset: 0x0
	[Nullable(2)]
	private T _result; //Field offset: 0x0
	[Nullable(2)]
	private ExceptionDispatchInfo _exceptionInfo; //Field offset: 0x0

	public override bool IsCompleted
	{
		 get { } //Length: 5
	}

	public Awaiter`1() { }

	public override void Complete(T result) { }

	private void Continue() { }

	public override bool get_IsCompleted() { }

	public override IAwaiter<T> GetAwaiter() { }

	public override T GetResult() { }

	public override void OnCompleted(Action continuation) { }

	public override void ThrowException(Exception exception) { }

}

