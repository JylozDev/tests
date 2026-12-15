namespace Game.ScreenContent;

public class ScreenLoadedContent
{
	[CompilerGenerated]
	private struct <Load>d__0 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public IEnumerable<ILoadedContent> content; //Field offset: 0x20
		private List<Task> <tasks>5__2; //Field offset: 0x28
		private IEnumerator<ILoadedContent> <>7__wrap2; //Field offset: 0x30
		private TaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Load>d__1 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public IEnumerable<ILoadedContent> content1; //Field offset: 0x20
		public IEnumerable<ILoadedContent> content2; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Load>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public IEnumerable<ILoadedContent>[] content; //Field offset: 0x20
		private IEnumerable<ILoadedContent>[] <>7__wrap1; //Field offset: 0x28
		private int <>7__wrap2; //Field offset: 0x30
		private TaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Unload>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public IEnumerable<ILoadedContent> content; //Field offset: 0x20
		private List<ILoadedContent> <sceneContents>5__2; //Field offset: 0x28
		private List<ILoadedContent> <otherContents>5__3; //Field offset: 0x30
		private List<ILoadedContent> <soundBankContents>5__4; //Field offset: 0x38
		private TaskAwaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Unload>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public IEnumerable<ILoadedContent> content1; //Field offset: 0x20
		public IEnumerable<ILoadedContent> content2; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Unload>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public IEnumerable<ILoadedContent>[] content; //Field offset: 0x20
		private IEnumerable<ILoadedContent>[] <>7__wrap1; //Field offset: 0x28
		private int <>7__wrap2; //Field offset: 0x30
		private TaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnloadResources>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public List<ILoadedContent> content; //Field offset: 0x20
		private List<Task> <tasks>5__2; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public ScreenLoadedContent() { }

	[AsyncStateMachine(typeof(<Load>d__0))]
	public static Task Load(IEnumerable<ILoadedContent> content) { }

	[AsyncStateMachine(typeof(<Load>d__1))]
	public static Task Load(IEnumerable<ILoadedContent> content1, IEnumerable<ILoadedContent> content2) { }

	[AsyncStateMachine(typeof(<Load>d__3))]
	public static Task Load(IEnumerable<ILoadedContent>[] content) { }

	public static Task LoadInParallel(IEnumerable<ILoadedContent> content1, IEnumerable<ILoadedContent> content2) { }

	[AsyncStateMachine(typeof(<Unload>d__4))]
	public static Task Unload(IEnumerable<ILoadedContent> content) { }

	[AsyncStateMachine(typeof(<Unload>d__6))]
	public static Task Unload(IEnumerable<ILoadedContent> content1, IEnumerable<ILoadedContent> content2) { }

	[AsyncStateMachine(typeof(<Unload>d__7))]
	public static Task Unload(IEnumerable<ILoadedContent>[] content) { }

	[AsyncStateMachine(typeof(<UnloadResources>d__5))]
	private static Task UnloadResources(List<ILoadedContent> content) { }

}

