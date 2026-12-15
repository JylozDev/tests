namespace Game.Start;

public class CommandLineConfigProvider : IConfigProvider
{
	[CompilerGenerated]
	private struct <Provide>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<StartGameError, GameConfig>> <>t__builder; //Field offset: 0x8
		public CommandLineConfigProvider <>4__this; //Field offset: 0x10
		private object <>u__1; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IConfigProvider _defaultConfig; //Field offset: 0x10
	private readonly IHttpTransport _httpTransport; //Field offset: 0x18
	private readonly ConnectGameLoggerModel _connectGameLoggerModel; //Field offset: 0x20
	private readonly AnalyticsGlobalModel _analyticsGlobalModel; //Field offset: 0x28

	public CommandLineConfigProvider(Options options, IHttpTransport httpTransport, ConnectGameLoggerModel connectGameLoggerModel, AnalyticsGlobalModel analyticsGlobalModel) { }

	private static List<String> ParseCommandLineConfigUrls() { }

	[AsyncStateMachine(typeof(<Provide>d__5))]
	public override IAwaiter<IEither`2<StartGameError, GameConfig>> Provide() { }

}

