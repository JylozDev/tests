namespace DevToDev.Core.External.Tools.Queue;

internal sealed class TaskQueue : ITaskQueue, IReleasable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		private struct <<Enqueue>b__1>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x0
			public <>c__DisplayClass6_0<T> <>4__this; //Field offset: 0x0
			private ConfiguredTaskAwaiter<T> <>u__1; //Field offset: 0x0

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public TaskQueue <>4__this; //Field offset: 0x0
		public TaskCompletionSource<T> taskCompletitionSource; //Field offset: 0x0
		public Func<Task`1<T>> task; //Field offset: 0x0
		public Func<Task> <>9__1; //Field offset: 0x0

		public <>c__DisplayClass6_0`1() { }

		internal void <Enqueue>b__0() { }

		[AsyncStateMachine(typeof(<<Enqueue>b__1>d))]
		internal Task <Enqueue>b__1() { }

	}

	private Queue<Action> normalPriorityTaskQueue; //Field offset: 0x10
	private Queue<Action> hightPriorityTaskQueue; //Field offset: 0x18
	private object lockObject; //Field offset: 0x20
	private bool executing; //Field offset: 0x28
	private bool released; //Field offset: 0x29

	public TaskQueue() { }

	public override Task<T> Enqueue(Func<Task`1<T>> task, TaskPriority priority) { }

	private void FinishWithResultAndInvokeNext(TaskCompletionSource<T> source, T result) { }

	public override void Release() { }

	private void TryInvokeNext() { }

}

