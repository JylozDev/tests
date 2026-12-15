namespace Game.Start;

public class ConfigProvider : IConfigProvider
{
	[CompilerGenerated]
	private struct <<Provide>b__9_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<HttpFail, HttpResponse>> <>t__builder; //Field offset: 0x8
		public ConfigProvider <>4__this; //Field offset: 0x10
		private string <url>5__2; //Field offset: 0x18
		private object <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Provide>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<StartGameError, GameConfig>> <>t__builder; //Field offset: 0x8
		public ConfigProvider <>4__this; //Field offset: 0x10
		private object <>u__1; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const int _configDownloadAttemptsCount = 3; //Field offset: 0x0
	private readonly IHttpTransport _httpTransport; //Field offset: 0x10
	private readonly ConfigParser _configParser; //Field offset: 0x18
	private readonly ConnectGameLoggerModel _connectGameLoggerModel; //Field offset: 0x20
	private readonly AnalyticsGlobalModel _analyticsGlobalModel; //Field offset: 0x28
	private readonly IUrlSelector _urlSelector; //Field offset: 0x30
	private readonly int _maxAttempts; //Field offset: 0x38
	private int _attempts; //Field offset: 0x3C

	public ConfigProvider(List<String> urls, IHttpTransport httpTransport, ConnectGameLoggerModel connectGameLoggerModel, AnalyticsGlobalModel analyticsGlobalModel) { }

	[AsyncStateMachine(typeof(<<Provide>b__9_0>d))]
	[CompilerGenerated]
	private IAwaiter<IEither`2<HttpFail, HttpResponse>> <Provide>b__9_0() { }

	private bool CheckCondition() { }

	private IEither<HttpFail, HttpResponse> DownloadFailed(HttpFail httpFail) { }

	[AsyncStateMachine(typeof(<Provide>d__9))]
	public override IAwaiter<IEither`2<StartGameError, GameConfig>> Provide() { }

}

