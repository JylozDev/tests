namespace Game.Network;

public class BattleReadyForInitUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <ReadyForInit>d__19 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public BattleReadyForInitUpdater <>4__this; //Field offset: 0x28
		private bool <isReconnectToActiveSession>5__2; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const long _plotUnderConstructionCooldown = 1000; //Field offset: 0x0
	private readonly GameModel _gameModel; //Field offset: 0x10
	private readonly IRoomConnection _roomConnectionsBattle; //Field offset: 0x18
	private readonly ConnectGameLoggerModel _connectGameLoggerModel; //Field offset: 0x20
	private readonly NetworkStatusModel _networkStatusModel; //Field offset: 0x28
	private readonly RoomConnectionInfo _roomConnectionInfo; //Field offset: 0x30
	private readonly RealmBattleStateModel _realmBattleStateModel; //Field offset: 0x38
	private readonly RegionUserBattleRoomModel _battleRoomModel; //Field offset: 0x40
	private readonly EosAntiCheatModel _eosAntiCheatModel; //Field offset: 0x48
	private readonly StartGameModel _startGameModel; //Field offset: 0x50
	private readonly IntroCinematicModel _introCinematicModel; //Field offset: 0x58
	private readonly INow _now; //Field offset: 0x60
	private bool _inProcess; //Field offset: 0x68
	private bool _isReady; //Field offset: 0x69
	private long _cooldownEndTs; //Field offset: 0x70

	public BattleReadyForInitUpdater(GameModel gameModel, IRoomConnection roomConnectionsBattle, ConnectGameLoggerModel connectGameLoggerModel) { }

	private static bool IsAlreadyReadyOnServer(IValue reason) { }

	private bool IsConnectedToOtherRoom() { }

	private bool IsStartGameIntroInProgress() { }

	[AsyncStateMachine(typeof(<ReadyForInit>d__19))]
	private void ReadyForInit() { }

	public override void Update() { }

}

