namespace Core.IO;

public class File : IFile
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public string path; //Field offset: 0x10
		public Byte[] data; //Field offset: 0x18

		public <>c__DisplayClass0_0() { }

		internal void <Save>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public string path; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		internal void <Delete>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public string path; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		internal Byte[] <Load>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public string path; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal bool <Exist>b__0() { }

	}

	[CompilerGenerated]
	private struct <Delete>d__1 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Exception, Unit>> <>t__builder; //Field offset: 0x8
		public string path; //Field offset: 0x10
		private TaskAwaiter <>u__1; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Exist>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Exception, Boolean>> <>t__builder; //Field offset: 0x8
		public string path; //Field offset: 0x10
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Load>d__2 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Exception, Byte[]>> <>t__builder; //Field offset: 0x8
		public string path; //Field offset: 0x10
		private TaskAwaiter<Byte[]> <>u__1; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Save>d__0 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Exception, Unit>> <>t__builder; //Field offset: 0x8
		public string path; //Field offset: 0x10
		public Byte[] data; //Field offset: 0x18
		private TaskAwaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public File() { }

	[AsyncStateMachine(typeof(<Delete>d__1))]
	public override IAwaiter<IEither`2<Exception, Unit>> Delete(string path) { }

	[AsyncStateMachine(typeof(<Exist>d__3))]
	public override IAwaiter<IEither`2<Exception, Boolean>> Exist(string path) { }

	[AsyncStateMachine(typeof(<Load>d__2))]
	public override IAwaiter<IEither`2<Exception, Byte[]>> Load(string path) { }

	[AsyncStateMachine(typeof(<Save>d__0))]
	public override IAwaiter<IEither`2<Exception, Unit>> Save(string path, Byte[] data) { }

}

