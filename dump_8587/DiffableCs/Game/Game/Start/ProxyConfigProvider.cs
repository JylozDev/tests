namespace Game.Start;

public class ProxyConfigProvider
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		private struct <<Provide>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncBuilder<IEither`2<HttpFail, HttpResponse>> <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass6_0 <>4__this; //Field offset: 0x10
			private string <url>5__2; //Field offset: 0x18
			private object <>u__1; //Field offset: 0x20

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public ProxyConfigProvider <>4__this; //Field offset: 0x10
		public IUrlSelector urlSelector; //Field offset: 0x18

		public <>c__DisplayClass6_0() { }

		[AsyncStateMachine(typeof(<<Provide>b__0>d))]
		internal IAwaiter<IEither`2<HttpFail, HttpResponse>> <Provide>b__0() { }

	}

	[CompilerGenerated]
	private struct <Provide>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Unit, Dictionary`2<String, List`1<IPAddress>>>> <>t__builder; //Field offset: 0x8
		public ProxyConfigProvider <>4__this; //Field offset: 0x10
		public List<String> urls; //Field offset: 0x18
		private object <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const int _configDownloadAttemptsCount = 3; //Field offset: 0x0
	private readonly IHttpTransport _httpTransport; //Field offset: 0x10
	private readonly ConnectGameLoggerModel _connectGameLoggerModel; //Field offset: 0x18
	private readonly AnalyticsGlobalModel _analyticsGlobalModel; //Field offset: 0x20
	private int _attempts; //Field offset: 0x28

	public ProxyConfigProvider(IHttpTransport httpTransport, ConnectGameLoggerModel connectGameLoggerModel, AnalyticsGlobalModel analyticsGlobalModel) { }

	private bool CheckCondition() { }

	private IEither<HttpFail, HttpResponse> LeftDownloadConfig(HttpFail httpFail, IUrlSelector urlSelector) { }

	private static Dictionary<String, List`1<IPAddress>> Parse(Dictionary<String, List`1<String>> hosts) { }

	[AsyncStateMachine(typeof(<Provide>d__6))]
	public IAwaiter<IEither`2<Unit, Dictionary`2<String, List`1<IPAddress>>>> Provide(List<String> urls) { }

}

