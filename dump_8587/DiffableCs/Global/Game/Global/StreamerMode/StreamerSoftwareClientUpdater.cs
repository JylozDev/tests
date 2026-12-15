namespace Game.Global.StreamerMode;

public class StreamerSoftwareClientUpdater : IDisposableUpdater, IUpdater, IDisposable
{
	[CompilerGenerated]
	private struct <SendConnectRequest>d__27 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public StreamerSoftwareClientUpdater <>4__this; //Field offset: 0x28
		private IStreamerSoftwareClient <client>5__2; //Field offset: 0x30
		private CancellationTokenSource <timeoutTokenSource>5__3; //Field offset: 0x38
		private object <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendSetCaptureRequest>d__28 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public StreamerSoftwareClientUpdater <>4__this; //Field offset: 0x28
		public bool isCaptureAvailable; //Field offset: 0x30
		public string sourceName; //Field offset: 0x38
		private CancellationTokenSource <timeoutTokenSource>5__2; //Field offset: 0x40
		private object <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static readonly TimeSpan _captureAvailableDelay; //Field offset: 0x0
	private static readonly TimeSpan _requestTimeout; //Field offset: 0x8
	private static readonly Dictionary<Int32, TimeSpan> _retryDelayByFails; //Field offset: 0x10
	private readonly GameSettingsModel _settings; //Field offset: 0x10
	private readonly StreamerModeModel _streamerModeModel; //Field offset: 0x18
	private readonly StreamerSoftware _streamerSoftware; //Field offset: 0x20
	private readonly string _ip; //Field offset: 0x28
	private readonly string _port; //Field offset: 0x30
	private readonly string _secret; //Field offset: 0x38
	private IStreamerSoftwareClient _softwareClient; //Field offset: 0x40
	private string _sourceName; //Field offset: 0x48
	private bool _isRequesting; //Field offset: 0x50
	private bool _isSynced; //Field offset: 0x51
	private bool _isDisposed; //Field offset: 0x52
	private Nullable<Single> _captureAvailableStartTime; //Field offset: 0x54
	private Nullable<Boolean> _requestedCaptureAvailable; //Field offset: 0x5C
	private Nullable<Boolean> _syncedCaptureAvailable; //Field offset: 0x5E
	private float _nextConnectTime; //Field offset: 0x60
	private float _nextSyncTime; //Field offset: 0x64
	private int _failsCount; //Field offset: 0x68

	private static StreamerSoftwareClientUpdater() { }

	public StreamerSoftwareClientUpdater(GameSettingsModel settings, StreamerModeModel streamerModeModel, StreamerSoftware streamerSoftware, string ip, string port, string secret) { }

	public override void Dispose() { }

	private void DisposeClient() { }

	private void FinishRequest() { }

	private bool GetCaptureAvailable() { }

	private float GetRetryDelay() { }

	[AsyncStateMachine(typeof(<SendConnectRequest>d__27))]
	private void SendConnectRequest() { }

	[AsyncStateMachine(typeof(<SendSetCaptureRequest>d__28))]
	private void SendSetCaptureRequest(string sourceName, bool isCaptureAvailable) { }

	private void StartRequest() { }

	public override void Update() { }

	private void UpdateCaptureState(string sourceName, bool isCaptureAvailable) { }

	private void UpdateConnection() { }

}

