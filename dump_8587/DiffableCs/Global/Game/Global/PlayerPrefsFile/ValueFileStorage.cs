namespace Game.Global.PlayerPrefsFile;

public class ValueFileStorage
{
	[CompilerGenerated]
	private struct <Read>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IEither`2<Exception, IValue>> <>t__builder; //Field offset: 0x8
		public ValueFileStorage <>4__this; //Field offset: 0x20
		private TaskAwaiter<IEither`2<Exception, Byte[]>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Write>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Maybe`1<Exception>> <>t__builder; //Field offset: 0x8
		public ValueFileStorage <>4__this; //Field offset: 0x20
		public IValue value; //Field offset: 0x28
		private TaskAwaiter<Maybe`1<Exception>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IFileStorage _fileStorage; //Field offset: 0x10
	private readonly IFormat _format; //Field offset: 0x18

	public ValueFileStorage(IFileStorage fileStorage, IFormat format) { }

	public Maybe<Exception> Delete() { }

	public bool Exist() { }

	[AsyncStateMachine(typeof(<Read>d__5))]
	public Task<IEither`2<Exception, IValue>> Read() { }

	[AsyncStateMachine(typeof(<Write>d__6))]
	public Task<Maybe`1<Exception>> Write(IValue value) { }

}

