namespace Game.Global.Auth;

public class GameTokenStorage
{
	[CompilerGenerated]
	private struct <Load>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Exception, String>> <>t__builder; //Field offset: 0x8
		public GameTokenStorage <>4__this; //Field offset: 0x10
		private object <>u__1; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const char _quote = '\u22'; //Field offset: 0x0
	private readonly string _path; //Field offset: 0x10
	private readonly IFile _file; //Field offset: 0x18

	public GameTokenStorage(string fileName) { }

	public IAwaiter<IEither`2<Exception, Boolean>> Exist() { }

	[AsyncStateMachine(typeof(<Load>d__5))]
	public IAwaiter<IEither`2<Exception, String>> Load() { }

	public IAwaiter<IEither`2<Exception, Unit>> Save(string gameToken) { }

}

