namespace DevToDev.Analytics.UnityWrapper.Windows.Dependencies.Migration;

internal class UnityWindowsMigrationReader : ISdkMigrationReader
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public string appKey; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		internal string <GetSourceDatabasePath>b__0() { }

	}

	[CompilerGenerated]
	private struct <GetSourceDatabasePath>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public string appKey; //Field offset: 0x20
		public UnityWindowsMigrationReader <>4__this; //Field offset: 0x28
		private TaskAwaiter<String> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <IsReadyToRead>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public UnityWindowsMigrationReader <>4__this; //Field offset: 0x20
		public string appKey; //Field offset: 0x28
		private TaskAwaiter<String> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TryRead>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<DeviceMigrationData> <>t__builder; //Field offset: 0x8
		public UnityWindowsMigrationReader <>4__this; //Field offset: 0x20
		public string appKey; //Field offset: 0x28
		private TaskAwaiter<String> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IUnityMigrationDataParser dataParser; //Field offset: 0x10
	private readonly IMainThreadDispatcher mainThreadDispatcher; //Field offset: 0x18

	public UnityWindowsMigrationReader(IUnityMigrationDataParser dataParser, IMainThreadDispatcher mainThreadDispatcher) { }

	[AsyncStateMachine(typeof(<GetSourceDatabasePath>d__5))]
	private Task<String> GetSourceDatabasePath(string appKey) { }

	[AsyncStateMachine(typeof(<IsReadyToRead>d__3))]
	public override Task<Boolean> IsReadyToRead(string appKey) { }

	[AsyncStateMachine(typeof(<TryRead>d__4))]
	public override Task<DeviceMigrationData> TryRead(string appKey) { }

}

