namespace Core.IO;

public class Directory : IDirectory
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public string path; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		internal String[] <GetFiles>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public string path; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		internal DirectoryInfo <CreateDirectory>b__0() { }

	}

	[CompilerGenerated]
	private struct <CreateDirectory>d__1 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Exception, Unit>> <>t__builder; //Field offset: 0x8
		public string path; //Field offset: 0x10
		private TaskAwaiter<DirectoryInfo> <>u__1; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetFiles>d__0 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Exception, String[]>> <>t__builder; //Field offset: 0x8
		public string path; //Field offset: 0x10
		private TaskAwaiter<String[]> <>u__1; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public Directory() { }

	[AsyncStateMachine(typeof(<CreateDirectory>d__1))]
	public override IAwaiter<IEither`2<Exception, Unit>> CreateDirectory(string path) { }

	[AsyncStateMachine(typeof(<GetFiles>d__0))]
	public override IAwaiter<IEither`2<Exception, String[]>> GetFiles(string path) { }

}

