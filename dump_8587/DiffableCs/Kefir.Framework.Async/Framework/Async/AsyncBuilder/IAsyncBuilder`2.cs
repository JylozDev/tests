namespace Framework.Async.AsyncBuilder;

[NullableContext(1)]
public interface IAsyncBuilder
{

	public TTask Task
	{
		 get { } //Length: 0
	}

	public void AwaitOnCompleted(ref TAwaiter awaiter, ref TStateMachine stateMachine) { }

	public void AwaitUnsafeOnCompleted(ref TAwaiter awaiter, ref TStateMachine stateMachine) { }

	public TTask get_Task() { }

	public void SetException(Exception exception) { }

	public void SetResult(TResult result) { }

	public void SetStateMachine(IAsyncStateMachine stateMachine) { }

	public void Start(ref TStateMachine stateMachine) { }

}

