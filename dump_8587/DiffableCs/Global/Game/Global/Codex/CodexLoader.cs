namespace Game.Global.Codex;

public class CodexLoader
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public CodexLoader <>4__this; //Field offset: 0x10
		public CodexPageView view; //Field offset: 0x18
		public CodexTip[] tips; //Field offset: 0x20

		public <>c__DisplayClass7_0() { }

		internal Task <Load>b__0() { }

	}

	[CompilerGenerated]
	private struct <Combine>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Task currentTask; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		public Func<Task> newTask; //Field offset: 0x30
		private TaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LoadAsync>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CodexPageView view; //Field offset: 0x20
		public CodexTip[] tips; //Field offset: 0x28
		public CodexLoader <>4__this; //Field offset: 0x30
		public CancellationToken token; //Field offset: 0x38
		private int <count>5__2; //Field offset: 0x40
		private CodexTip[] <>7__wrap2; //Field offset: 0x48
		private int <>7__wrap3; //Field offset: 0x50
		private TaskAwaiter <>u__1; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnloadAsync>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Task task; //Field offset: 0x20
		public CodexLoader <>4__this; //Field offset: 0x28
		public CodexPageView view; //Field offset: 0x30
		private TaskAwaiter <>u__1; //Field offset: 0x38
		private Enumerator<CodexTip[]> <>7__wrap1; //Field offset: 0x40
		private CodexTip[] <>7__wrap2; //Field offset: 0x58
		private int <>7__wrap3; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private static readonly CodexLoader <Get>k__BackingField; //Field offset: 0x0
	private readonly HashSet<CodexTip[]> _loadedTips; //Field offset: 0x10
	private CancellationTokenSource _cancellationTokenSource; //Field offset: 0x18
	private Task _task; //Field offset: 0x20

	public static CodexLoader Get
	{
		[CompilerGenerated]
		 get { } //Length: 78
	}

	private static CodexLoader() { }

	private CodexLoader() { }

	[AsyncStateMachine(typeof(<Combine>d__11))]
	private Task Combine(CancellationToken token, Task currentTask, Func<Task> newTask) { }

	[CompilerGenerated]
	public static CodexLoader get_Get() { }

	public void Load(CodexPageView view, CodexTip[] tips) { }

	[AsyncStateMachine(typeof(<LoadAsync>d__9))]
	private Task LoadAsync(CancellationToken token, CodexPageView view, CodexTip[] tips) { }

	public void Unload(CodexPageView view) { }

	[AsyncStateMachine(typeof(<UnloadAsync>d__10))]
	private Task UnloadAsync(Task task, CodexPageView view) { }

}

