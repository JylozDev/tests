namespace Game.LoadingScreen;

public class LoadingScreenUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <LoadScreenContent>d__26 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LoadingScreenUpdater <>4__this; //Field offset: 0x20
		private IScreenContentConfig <content>5__2; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30
		private TaskAwaiter<ContentWaitResult> <>u__2; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UnloadContent>d__27 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LoadingScreenUpdater <>4__this; //Field offset: 0x20
		private AsyncOperation <unloading>5__2; //Field offset: 0x28
		private YieldAwaiter <>u__1; //Field offset: 0x30
		private TaskAwaiter <>u__2; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UpdateContent>d__25 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public LoadingScreenUpdater <>4__this; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitContentActual>d__28 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<ContentWaitResult> <>t__builder; //Field offset: 0x8
		public LoadingScreenUpdater <>4__this; //Field offset: 0x20
		public IScreenContentConfig content; //Field offset: 0x28
		private float <timeoutTime>5__2; //Field offset: 0x30
		private bool <waited>5__3; //Field offset: 0x34
		private YieldAwaiter <>u__1; //Field offset: 0x35

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private enum ContentWaitResult : int
	{
		Ready = 0,
		ScreenChanged = 1,
		Timeout = 2,
	}

	private const float _waitContentActualTimeoutSec = 30; //Field offset: 0x0
	private static readonly Int32[] _longLoadingThresholdsSec; //Field offset: 0x0
	private readonly LoadingModel _model; //Field offset: 0x10
	private readonly NetworkStatusModel _networkStatusModel; //Field offset: 0x18
	private readonly InputHandlersManager _inputHandlersManager; //Field offset: 0x20
	private readonly ScreensContent _screensContent; //Field offset: 0x28
	private readonly HashSet<ILoadedContent> _loaded; //Field offset: 0x30
	private readonly LoadingScreenInputHandler _inputHandler; //Field offset: 0x38
	private ILoadScreen _loadScreen; //Field offset: 0x40
	private IDisposable _currentScreen; //Field offset: 0x48
	private bool _isLoadingContent; //Field offset: 0x50
	private bool _isInputShielded; //Field offset: 0x51
	private bool _isLoadingTracked; //Field offset: 0x52
	private float _loadingStartTime; //Field offset: 0x54
	private int _nextLongLoadingThresholdIndex; //Field offset: 0x58

	private static LoadingScreenUpdater() { }

	public LoadingScreenUpdater(LoadingModel model, NetworkStatusModel networkStatusModel, InputHandlersManager inputHandlersManager, ScreensContent screensContent) { }

	private void DisposeCurrentScreen() { }

	private void FailLoadingScreen() { }

	protected virtual void Finalize() { }

	private void InterruptLoadingScreen() { }

	private bool IsLoadScreenActual() { }

	private Task LoadContent(IScreenContentConfig content) { }

	[AsyncStateMachine(typeof(<LoadScreenContent>d__26))]
	private Task LoadScreenContent() { }

	private void ShieldInput() { }

	private void StartLoadingTracking() { }

	[AsyncStateMachine(typeof(<UnloadContent>d__27))]
	private Task UnloadContent() { }

	private void UnshieldInput() { }

	public override void Update() { }

	[AsyncStateMachine(typeof(<UpdateContent>d__25))]
	private void UpdateContent() { }

	private void UpdateLongLoadingLog() { }

	[AsyncStateMachine(typeof(<WaitContentActual>d__28))]
	private Task<ContentWaitResult> WaitContentActual(IScreenContentConfig content) { }

}

