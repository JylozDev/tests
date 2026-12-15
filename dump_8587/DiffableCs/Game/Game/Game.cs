namespace Game;

public class Game
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IPAddress, Boolean> <>9__40_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Init>b__40_0(IPAddress arg) { }

	}

	[CompilerGenerated]
	private struct <Start>d__38 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public Game <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ViewContainer _viewContainer; //Field offset: 0x10
	private readonly IScheduler _scheduler; //Field offset: 0x18
	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private readonly InputDeviceResolver _inputDeviceResolver; //Field offset: 0x28
	private readonly IHttpTransport _httpTransport; //Field offset: 0x30
	private readonly ConnectGameLoggerModel _connectGameLogger; //Field offset: 0x38
	private readonly BuiltInStartGameProcessor _builtInStartGameProcessor; //Field offset: 0x40
	private readonly IEosPlatformInterfaceProvider _eosPlatformInterfaceProvider; //Field offset: 0x48
	private readonly IEosAuthorizer _eosAuthorizer; //Field offset: 0x50
	private readonly AnalyticsProviders _analyticsProviders; //Field offset: 0x58
	private readonly IUpdater _builtInUpdater; //Field offset: 0x60
	private readonly IUpdater _loadingScreenViewUpdater; //Field offset: 0x68
	private readonly StopwatchNow _realNow; //Field offset: 0x70
	private readonly GameErrorHandler _gameErrorHandler; //Field offset: 0x78
	private readonly GameExceptionHandlersBinder _gameExceptionHandlersBinder; //Field offset: 0x80
	private readonly ISteamAdapter _steamAdapter; //Field offset: 0x88
	private readonly ProxyConfigProvider _proxyConfigProvider; //Field offset: 0x90
	private StartGameProcessor _startGameProcessor; //Field offset: 0x98
	private RoomConnections _roomConnections; //Field offset: 0xA0
	private ClientHost _userHost; //Field offset: 0xA8
	private ClientHost _regionHost; //Field offset: 0xB0
	private ClientHost _battleHost; //Field offset: 0xB8
	private IServerAdapter _serverAdapter; //Field offset: 0xC0
	private IDisposableUpdater _streamerModeUpdater; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly BuiltInModel <BuiltInModel>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private GameModel <GameModel>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private IPaymentsProcessor <PaymentsProcessor>k__BackingField; //Field offset: 0xE0

	public BuiltInModel BuiltInModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private GameModel GameModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	private static bool IsConnectionKeptOnPause
	{
		private get { } //Length: 3
	}

	public private IPaymentsProcessor PaymentsProcessor
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public RoomConnections RoomConnections
	{
		 get { } //Length: 8
	}

	public Game(IScheduler scheduler, ViewContainer viewContainer) { }

	public void ApplicationQuit() { }

	private void FailStart(StartGameError error) { }

	[CompilerGenerated]
	public BuiltInModel get_BuiltInModel() { }

	[CompilerGenerated]
	public GameModel get_GameModel() { }

	private static bool get_IsConnectionKeptOnPause() { }

	[CompilerGenerated]
	public IPaymentsProcessor get_PaymentsProcessor() { }

	public RoomConnections get_RoomConnections() { }

	private void Init(GameConfig gameConfig, References references, ValueFileStorage settingsStorage) { }

	public void Pause() { }

	[CompilerGenerated]
	private void set_GameModel(GameModel value) { }

	[CompilerGenerated]
	private void set_PaymentsProcessor(IPaymentsProcessor value) { }

	[AsyncStateMachine(typeof(<Start>d__38))]
	public void Start() { }

	public void Stop() { }

	public void Unpause() { }

	public void Update() { }

}

