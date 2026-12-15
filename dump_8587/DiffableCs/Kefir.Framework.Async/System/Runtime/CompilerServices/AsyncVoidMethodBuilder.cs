namespace System.Runtime.CompilerServices;

[Nullable(0)]
[NullableContext(1)]
public struct AsyncVoidMethodBuilder
{
	[Nullable(2)]
	private IStateMachineRunner _runner; //Field offset: 0x0

	public void AwaitOnCompleted(ref TAwaiter awaiter, ref TStateMachine stateMachine) { }

	public void AwaitUnsafeOnCompleted(ref TAwaiter awaiter, ref TStateMachine stateMachine) { }

	private void Clear() { }

	public static AsyncVoidMethodBuilder Create() { }

	public void SetException(Exception exception) { }

	public void SetResult() { }

	public void SetStateMachine(IAsyncStateMachine stateMachine) { }

	public void Start(ref TStateMachine stateMachine) { }

}

