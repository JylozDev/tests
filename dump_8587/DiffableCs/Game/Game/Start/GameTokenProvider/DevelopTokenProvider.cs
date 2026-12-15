namespace Game.Start.GameTokenProvider;

public class DevelopTokenProvider : ITokenProvider
{
	[CompilerGenerated]
	private struct <Provide>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<StartGameError, String>> <>t__builder; //Field offset: 0x8
		public DevelopTokenProvider <>4__this; //Field offset: 0x10
		private string <gameToken>5__2; //Field offset: 0x18
		private object <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly GameTokenStorage _gameTokenStorage; //Field offset: 0x10
	private readonly IGhApiClient _ghApiClient; //Field offset: 0x18

	public DevelopTokenProvider(GameTokenStorage gameTokenStorage, IGhApiClient ghApiClient) { }

	[AsyncStateMachine(typeof(<Provide>d__3))]
	public override IAwaiter<IEither`2<StartGameError, String>> Provide() { }

}

