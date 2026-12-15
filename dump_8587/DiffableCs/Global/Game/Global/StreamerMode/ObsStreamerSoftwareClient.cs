namespace Game.Global.StreamerMode;

public class ObsStreamerSoftwareClient : IStreamerSoftwareClient, IDisposable
{
	[CompilerGenerated]
	private struct <Connect>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<StreamerSoftwareError, Unit>> <>t__builder; //Field offset: 0x8
		public ObsStreamerSoftwareClient <>4__this; //Field offset: 0x10
		public string ip; //Field offset: 0x18
		public string port; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public string secret; //Field offset: 0x30
		private TaskAwaiter <>u__1; //Field offset: 0x38
		private TaskAwaiter<JObject> <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Receive>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<JObject> <>t__builder; //Field offset: 0x8
		public ObsStreamerSoftwareClient <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private Byte[] <buffer>5__2; //Field offset: 0x30
		private MemoryStream <stream>5__3; //Field offset: 0x38
		private TaskAwaiter<WebSocketReceiveResult> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Request>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IEither`2<StreamerSoftwareError, JToken>> <>t__builder; //Field offset: 0x8
		public ObsStreamerSoftwareClient <>4__this; //Field offset: 0x20
		public string requestType; //Field offset: 0x28
		public JObject requestData; //Field offset: 0x30
		public CancellationToken cancellationToken; //Field offset: 0x38
		private TaskAwaiter <>u__1; //Field offset: 0x40
		private TaskAwaiter<JObject> <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetCaptureAvailable>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<StreamerSoftwareError, Unit>> <>t__builder; //Field offset: 0x8
		public ObsStreamerSoftwareClient <>4__this; //Field offset: 0x10
		public string sourceName; //Field offset: 0x18
		public bool isAvailable; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private bool <isAppliedByCache>5__2; //Field offset: 0x30
		private string <sceneName>5__3; //Field offset: 0x38
		private TaskAwaiter<IEither`2<StreamerSoftwareError, JToken>> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const int _identifyOpCode = 1; //Field offset: 0x0
	private const int _identifiedOpCode = 2; //Field offset: 0x0
	private const int _requestOpCode = 6; //Field offset: 0x0
	private const int _rpcVersion = 1; //Field offset: 0x0
	private readonly ClientWebSocket _socket; //Field offset: 0x10
	private string _sceneName; //Field offset: 0x18
	private string _sourceName; //Field offset: 0x20
	private JToken _sceneItemId; //Field offset: 0x28

	public ObsStreamerSoftwareClient() { }

	[AsyncStateMachine(typeof(<Connect>d__8))]
	public override IAwaiter<IEither`2<StreamerSoftwareError, Unit>> Connect(string ip, string port, string secret, CancellationToken cancellationToken) { }

	public override void Dispose() { }

	private static IEither<StreamerSoftwareError, Unit> Fail(ErrorType type, string message) { }

	[AsyncStateMachine(typeof(<Receive>d__14))]
	private Task<JObject> Receive(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<Request>d__11))]
	private Task<IEither`2<StreamerSoftwareError, JToken>> Request(string requestType, JObject requestData, CancellationToken cancellationToken) { }

	private static JObject SceneItemEnabledData(string sceneName, JToken sceneItemId, bool isAvailable) { }

	private Task Send(JObject message, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<SetCaptureAvailable>d__9))]
	public override IAwaiter<IEither`2<StreamerSoftwareError, Unit>> SetCaptureAvailable(string sourceName, bool isAvailable, CancellationToken cancellationToken) { }

	private static string Sha256Base64(string value) { }

}

