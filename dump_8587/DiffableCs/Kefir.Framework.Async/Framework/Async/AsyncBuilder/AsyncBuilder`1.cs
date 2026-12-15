namespace Framework.Async.AsyncBuilder;

[Nullable(0)]
[NullableContext(1)]
public class AsyncBuilder : IAsyncBuilder<IAwaiter`1<T>, T>
{
	[Nullable(2)]
	private IStateMachineRunner _runner; //Field offset: 0x0
	private readonly Awaiter<T> _awaiter; //Field offset: 0x0

	public override IAwaiter<T> Task
	{
		 get { } //Length: 5
	}

	public AsyncBuilder`1() { }

	public override void AwaitOnCompleted(ref TAwaiter awaiter, ref TStateMachine stateMachine) { }

	public override void AwaitUnsafeOnCompleted(ref TAwaiter awaiter, ref TStateMachine stateMachine) { }

	private void Clear() { }

	public static AsyncBuilder<T> Create() { }

	public override IAwaiter<T> get_Task() { }

	public override void SetException(Exception exception) { }

	public override void SetResult(T result) { }

	public override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	public override void Start(ref TStateMachine stateMachine) { }

}

