namespace Game.Start;

public class StartGameProcessor
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0})]
		public static Action<Scope, HardwareInfo> <>9__19_0; //Field offset: 0x8
		public static Func<Locale, String> <>9__30_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <CheckHardware>b__19_0(Scope scope, HardwareInfo info) { }

		internal string <GetGameLocalization>b__30_0(Locale x) { }

	}

	[CompilerGenerated]
	private struct <CheckHardware>d__19 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public StartGameProcessor <>4__this; //Field offset: 0x10
		private object <>u__1; //Field offset: 0x18

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DownloadAndCache>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<StartGameError, Unit>> <>t__builder; //Field offset: 0x8
		public StartGameProcessor <>4__this; //Field offset: 0x10
		private YieldAwaiter <>u__1; //Field offset: 0x18
		private object <>u__2; //Field offset: 0x20
		private IList<IResourceLocation> <locations>5__2; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LoadAndInstantiateGameObject>d__26 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public string key; //Field offset: 0x28
		private AsyncOperationHandle<GameObject> <handle>5__2; //Field offset: 0x30
		private TaskAwaiter<GameObject> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Process>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<StartGameError, Unit>> <>t__builder; //Field offset: 0x8
		public StartGameProcessor <>4__this; //Field offset: 0x10
		public SettingsModel settings; //Field offset: 0x18
		private string <authToken>5__2; //Field offset: 0x20
		private object <>u__1; //Field offset: 0x28
		private TaskAwaiter<ITokenProvider> <>u__2; //Field offset: 0x30
		private TaskAwaiter <>u__3; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ResolveAuthToken>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<StartGameError, String>> <>t__builder; //Field offset: 0x8
		public StartGameProcessor <>4__this; //Field offset: 0x10
		public ITokenProvider tokenProvider; //Field offset: 0x18
		public int urlsCount; //Field offset: 0x20
		private List<StartGameError> <errors>5__2; //Field offset: 0x28
		private int <attempt>5__3; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <WaitForScreen>d__27 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public StartGameProcessor <>4__this; //Field offset: 0x20
		public IDeferred<Unit> awaiter; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <WaitForScreen>d__27(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private readonly GameModel _gameModel; //Field offset: 0x10
	private readonly ViewContainer _viewContainer; //Field offset: 0x18
	private readonly ScreenManager _screenManager; //Field offset: 0x20
	private readonly NetworkConfig _networkConfig; //Field offset: 0x28
	private readonly IScheduler _scheduler; //Field offset: 0x30
	private readonly IRoomConnections _roomConnections; //Field offset: 0x38
	private readonly IGhApiClient _ghApiClient; //Field offset: 0x40
	private readonly IUrlSelector _ghUrlSelector; //Field offset: 0x48
	private readonly RemoteContentDownloader _remoteContentDownloader; //Field offset: 0x50
	private readonly MobileConnectionDialogModel _mobileConnectionDialogModel; //Field offset: 0x58
	private readonly ValueFileStorage _settingsDataStorage; //Field offset: 0x60
	private readonly BuiltInModel _builtInModel; //Field offset: 0x68
	private readonly GameErrorHandler _gameErrorHandler; //Field offset: 0x70

	public StartGameProcessor(BuiltInModel builtInModel, GameModel gameModel, ViewContainer viewContainer, ScreenManager screenManager, Options options, ValueFileStorage settingsDataStorage, NetworkConfig networkConfig, IScheduler scheduler, IRoomConnections roomConnections, IGhApiClient ghApiClient, IUrlSelector ghUrlSelector, GameErrorHandler gameErrorHandler) { }

	[CompilerGenerated]
	private void <Process>b__14_0(ref OnClientIntegrityViolatedCallbackInfo data) { }

	private void ChangeStartLoadingStepByNetwork() { }

	[AsyncStateMachine(typeof(<CheckHardware>d__19))]
	private IAwaiter<Boolean> CheckHardware() { }

	private static StartGameError CreateAntiCheatViolationError(AntiCheatClientViolationType violationType, string violationMessage) { }

	[AsyncStateMachine(typeof(<DownloadAndCache>d__21))]
	private IAwaiter<IEither`2<StartGameError, Unit>> DownloadAndCache() { }

	private HardwareIssue FindHardwareIssue(HardwareInfo hardwareInfo) { }

	private static String[] GetGameLocalization() { }

	private void InstantiateCheatManager() { }

	private void InstantiateFrameStatistics() { }

	private static bool IsFixedByGameFilesIntegrityCheck(AntiCheatClientViolationType violationType) { }

	private static bool IsHardwareCheckSkipped() { }

	private static IEither<StartGameError, Unit> Left(StartGameError error) { }

	[AsyncStateMachine(typeof(<LoadAndInstantiateGameObject>d__26))]
	private static void LoadAndInstantiateGameObject(string key) { }

	[AsyncStateMachine(typeof(<Process>d__14))]
	public IAwaiter<IEither`2<StartGameError, Unit>> Process(SettingsModel settings) { }

	[AsyncStateMachine(typeof(<ResolveAuthToken>d__22))]
	private IAwaiter<IEither`2<StartGameError, String>> ResolveAuthToken(ITokenProvider tokenProvider, int urlsCount) { }

	private void SendViolationType(AntiCheatClientViolationType violationType) { }

	private static GameStartStep ToGameStartStep(NetworkStep step) { }

	[IteratorStateMachine(typeof(<WaitForScreen>d__27))]
	private IEnumerator WaitForScreen(IDeferred<Unit> awaiter) { }

}

