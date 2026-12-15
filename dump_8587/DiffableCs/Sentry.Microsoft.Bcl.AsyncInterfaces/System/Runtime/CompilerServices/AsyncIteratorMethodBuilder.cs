namespace System.Runtime.CompilerServices;

[Nullable(0)]
[NullableContext(1)]
internal struct AsyncIteratorMethodBuilder
{
	private AsyncTaskMethodBuilder _methodBuilder; //Field offset: 0x0
	private object _id; //Field offset: 0x18

	internal object ObjectIdForDebugger
	{
		internal get { } //Length: 114
	}

	public void AwaitOnCompleted(ref TAwaiter awaiter, ref TStateMachine stateMachine) { }

	public void AwaitUnsafeOnCompleted(ref TAwaiter awaiter, ref TStateMachine stateMachine) { }

	public void Complete() { }

	public static AsyncIteratorMethodBuilder Create() { }

	internal object get_ObjectIdForDebugger() { }

	public void MoveNext(ref TStateMachine stateMachine) { }

}

