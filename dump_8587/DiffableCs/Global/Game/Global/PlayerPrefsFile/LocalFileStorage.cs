namespace Game.Global.PlayerPrefsFile;

public class LocalFileStorage : IFileStorage
{
	[CompilerGenerated]
	private struct <Read>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IEither`2<Exception, Byte[]>> <>t__builder; //Field offset: 0x8
		public LocalFileStorage <>4__this; //Field offset: 0x20
		private TaskAwaiter<Byte[]> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Write>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Maybe`1<Exception>> <>t__builder; //Field offset: 0x8
		public LocalFileStorage <>4__this; //Field offset: 0x20
		public Byte[] value; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly string _path; //Field offset: 0x10

	public LocalFileStorage(string path) { }

	public override Maybe<Exception> Delete() { }

	public override bool Exist() { }

	[AsyncStateMachine(typeof(<Read>d__3))]
	public override Task<IEither`2<Exception, Byte[]>> Read() { }

	[AsyncStateMachine(typeof(<Write>d__4))]
	public override Task<Maybe`1<Exception>> Write(Byte[] value) { }

}

