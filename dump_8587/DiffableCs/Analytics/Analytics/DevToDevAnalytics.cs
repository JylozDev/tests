namespace Analytics;

public class DevToDevAnalytics : IDisposable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public TaskCompletionSource<Boolean> completionSource; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		internal void <Initialize>b__0() { }

	}

	[CompilerGenerated]
	private struct <Initialize>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public DevToDevAnalytics <>4__this; //Field offset: 0x20
		private Task<Boolean> <initializationTask>5__2; //Field offset: 0x28
		private TaskAwaiter<Task> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const float _initializationTimeout = 5; //Field offset: 0x0
	private readonly string _token; //Field offset: 0x10
	private readonly string _appVersion; //Field offset: 0x18
	private bool _isInitialized; //Field offset: 0x20

	public DevToDevAnalytics(string token) { }

	public override void Dispose() { }

	[AsyncStateMachine(typeof(<Initialize>d__5))]
	public Task Initialize() { }

	public void SetCurrentLevel(int level) { }

	public void SetUserId(string uid) { }

}

