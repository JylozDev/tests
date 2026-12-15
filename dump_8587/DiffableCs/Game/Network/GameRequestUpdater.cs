namespace Network;

public class GameRequestUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <Game>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public string authToken; //Field offset: 0x28
		public GameRequestUpdater <>4__this; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly RoomConnectionInfo _userConnectionInfo; //Field offset: 0x10
	private readonly IGhApiClient _ghApiClient; //Field offset: 0x18
	private readonly IUrlSelector _ghUrlSelector; //Field offset: 0x20
	private readonly ConnectionState _connectionState; //Field offset: 0x28
	private readonly NetworkConfig _networkConfig; //Field offset: 0x30
	private readonly ReconnectDialogModel _reconnectDialogModel; //Field offset: 0x38
	private readonly LocalizedString _connectionLostDescription; //Field offset: 0x40
	private readonly ConnectGameLoggerModel _connectGameLoggerModel; //Field offset: 0x48
	private readonly AnalyticsGlobalModel _analyticsGlobalModel; //Field offset: 0x50
	private float _lastTimeoutRequestEndTs; //Field offset: 0x58
	private bool _isReconnectDialogRequested; //Field offset: 0x5C

	public GameRequestUpdater(IGhApiClient ghApiClient, IUrlSelector ghUrlSelector, ConnectionState connectionState, NetworkConfig networkConfig, ReconnectDialogModel reconnectDialogModel, LocalizedString connectionLostDescription, ConnectGameLoggerModel connectGameLoggerModel, AnalyticsGlobalModel analyticsGlobalModel) { }

	[AsyncStateMachine(typeof(<Game>d__13))]
	private void Game(string authToken) { }

	public override void Update() { }

}

