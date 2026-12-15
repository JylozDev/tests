namespace DevToDev.Core.External.Tools.Queue;

[Extension]
internal static class TaskQueueExtension
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		private struct <<EnqueueWithoutCallback>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder<Task> <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass0_0 <>4__this; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public Action action; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[AsyncStateMachine(typeof(<<EnqueueWithoutCallback>b__0>d))]
		internal Task<Task> <EnqueueWithoutCallback>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		private struct <<EnqueueWithoutCallback>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder<Task> <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass1_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public Func<Task> taskGenerator; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		[AsyncStateMachine(typeof(<<EnqueueWithoutCallback>b__0>d))]
		internal Task<Task> <EnqueueWithoutCallback>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		private struct <<EnqueueWithCallback>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder<Task> <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass3_0 <>4__this; //Field offset: 0x20
			private TaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public Func<Task> taskGenerator; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		[AsyncStateMachine(typeof(<<EnqueueWithCallback>b__0>d))]
		internal Task<Task> <EnqueueWithCallback>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		private struct <<EnqueueWithCallback>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
			public <>c__DisplayClass4_0<T> <>4__this; //Field offset: 0x0

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public Func<T> taskGenerator; //Field offset: 0x0

		public <>c__DisplayClass4_0`1() { }

		[AsyncStateMachine(typeof(<<EnqueueWithCallback>b__0>d))]
		internal Task<T> <EnqueueWithCallback>b__0() { }

	}

	[CompilerGenerated]
	private struct <EnqueueWithCallback>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Func<Task> taskGenerator; //Field offset: 0x20
		public ITaskQueue taskQueue; //Field offset: 0x28
		public TaskPriority priority; //Field offset: 0x30
		private ConfiguredTaskAwaiter<Task> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <EnqueueWithCallback>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		public Func<T> taskGenerator; //Field offset: 0x0
		public ITaskQueue taskQueue; //Field offset: 0x0
		public TaskPriority priority; //Field offset: 0x0
		private ConfiguredTaskAwaiter<T> <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <EnqueueWithCallback>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		public ITaskQueue taskQueue; //Field offset: 0x0
		public Func<Task`1<T>> taskGenerator; //Field offset: 0x0
		public TaskPriority priority; //Field offset: 0x0
		private ConfiguredTaskAwaiter<T> <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	[AsyncStateMachine(typeof(<EnqueueWithCallback>d__3))]
	[Extension]
	public static Task EnqueueWithCallback(ITaskQueue taskQueue, Func<Task> taskGenerator, TaskPriority priority = 0) { }

	[AsyncStateMachine(typeof(<EnqueueWithCallback>d__4`1))]
	[Extension]
	public static Task<T> EnqueueWithCallback(ITaskQueue taskQueue, Func<T> taskGenerator, TaskPriority priority = 0) { }

	[AsyncStateMachine(typeof(<EnqueueWithCallback>d__5`1))]
	[Extension]
	public static Task<T> EnqueueWithCallback(ITaskQueue taskQueue, Func<Task`1<T>> taskGenerator, TaskPriority priority = 0) { }

	[Extension]
	public static void EnqueueWithoutCallback(ITaskQueue taskQueue, Action action, TaskPriority priority = 0) { }

	[Extension]
	public static void EnqueueWithoutCallback(ITaskQueue taskQueue, Func<Task> taskGenerator, TaskPriority priority = 0) { }

	[Extension]
	public static void EnqueueWithoutCallback(ITaskQueue taskQueue, Func<Task`1<T>> taskGenerator, TaskPriority priority = 0) { }

}

