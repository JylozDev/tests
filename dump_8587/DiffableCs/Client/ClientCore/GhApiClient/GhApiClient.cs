namespace ClientCore.GhApiClient;

public class GhApiClient : IGhApiClient
{
	[CompilerGenerated]
	private struct <Game>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<HttpFail, GameResponse>> <>t__builder; //Field offset: 0x8
		public GhApiClient <>4__this; //Field offset: 0x10
		public string authToken; //Field offset: 0x18
		private string <url>5__2; //Field offset: 0x20
		private object <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LoginSteam>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<HttpFail, LoginResponse>> <>t__builder; //Field offset: 0x8
		public GhApiClient <>4__this; //Field offset: 0x10
		public string ticket; //Field offset: 0x18
		private string <url>5__2; //Field offset: 0x20
		private object <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LoginTest>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<HttpFail, LoginResponse>> <>t__builder; //Field offset: 0x8
		public GhApiClient <>4__this; //Field offset: 0x10
		public string uid; //Field offset: 0x18
		private string <url>5__2; //Field offset: 0x20
		private object <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IHttpTransport _transport; //Field offset: 0x10
	private readonly IUrlSelector _urlSelector; //Field offset: 0x18

	public GhApiClient(IHttpTransport transport, IUrlSelector urlSelector) { }

	private static Uri BuildUri(string url, string path, ValueTuple<String, String>[] arguments) { }

	[AsyncStateMachine(typeof(<Game>d__3))]
	public override IAwaiter<IEither`2<HttpFail, GameResponse>> Game(string authToken) { }

	private IEither<HttpFail, GameResponse> GameFailed(HttpFail httpFail) { }

	private IEither<HttpFail, LoginResponse> LoginFailed(HttpFail httpFail) { }

	[AsyncStateMachine(typeof(<LoginSteam>d__5))]
	public override IAwaiter<IEither`2<HttpFail, LoginResponse>> LoginSteam(string ticket) { }

	[AsyncStateMachine(typeof(<LoginTest>d__4))]
	public override IAwaiter<IEither`2<HttpFail, LoginResponse>> LoginTest(string uid) { }

}

