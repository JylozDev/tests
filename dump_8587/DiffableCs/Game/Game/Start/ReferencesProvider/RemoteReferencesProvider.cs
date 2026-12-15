namespace Game.Start.ReferencesProvider;

public class RemoteReferencesProvider : IReferencesProvider
{
	[CompilerGenerated]
	private struct <<Provide>b__7_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<HttpFail, HttpResponse>> <>t__builder; //Field offset: 0x8
		public RemoteReferencesProvider <>4__this; //Field offset: 0x10
		private string <url>5__2; //Field offset: 0x18
		private object <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Provide>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<StartGameError, References>> <>t__builder; //Field offset: 0x8
		public RemoteReferencesProvider <>4__this; //Field offset: 0x10
		public List<String> referencesUrls; //Field offset: 0x18
		public string referencesHash; //Field offset: 0x20
		private object <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const short _referencesDownloadAttemptsCount = 3; //Field offset: 0x0
	private readonly IHttpTransport _httpTransport; //Field offset: 0x10
	private readonly ConnectGameLoggerModel _connectGameLoggerModel; //Field offset: 0x18
	private readonly AnalyticsGlobalModel _analyticsGlobalModel; //Field offset: 0x20
	private int _maxAttempts; //Field offset: 0x28
	private IUrlSelector _urlSelector; //Field offset: 0x30

	public RemoteReferencesProvider(IHttpTransport httpTransport, ConnectGameLoggerModel connectGameLoggerModel, AnalyticsGlobalModel analyticsGlobalModel) { }

	[AsyncStateMachine(typeof(<<Provide>b__7_0>d))]
	[CompilerGenerated]
	private IAwaiter<IEither`2<HttpFail, HttpResponse>> <Provide>b__7_0() { }

	private bool CheckCondition() { }

	private IEither<HttpFail, HttpResponse> DownloadFailed(HttpFail httpFail) { }

	[AsyncStateMachine(typeof(<Provide>d__7))]
	public override IAwaiter<IEither`2<StartGameError, References>> Provide(List<String> referencesUrls, string referencesHash) { }

}

