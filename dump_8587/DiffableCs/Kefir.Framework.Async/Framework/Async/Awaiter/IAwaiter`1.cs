namespace Framework.Async.Awaiter;

[AsyncMethodBuilder(typeof(AsyncBuilder`1))]
[NullableContext(1)]
public interface IAwaiter : INotifyCompletion
{

	public bool IsCompleted
	{
		 get { } //Length: 0
	}

	public bool get_IsCompleted() { }

	public IAwaiter<T> GetAwaiter() { }

	public T GetResult() { }

}

