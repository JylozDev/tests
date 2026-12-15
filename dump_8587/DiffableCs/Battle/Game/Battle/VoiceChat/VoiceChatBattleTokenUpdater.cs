namespace Game.Battle.VoiceChat;

public class VoiceChatBattleTokenUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <SendVoiceRoomTokenMessage>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public VoiceChatBattleTokenUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const float _requestCooldown = 1; //Field offset: 0x0
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly TimeModel _timeModel; //Field offset: 0x18
	private readonly VoiceChatBattleRoomModel _voiceChatBattleRoomModel; //Field offset: 0x20
	private readonly IRoomConnection _battleRoomConnection; //Field offset: 0x28
	private readonly RoomConnectionInfo _battleConnectionInfo; //Field offset: 0x30
	private bool _isClientRequesting; //Field offset: 0x38
	private bool _isWaitingServerData; //Field offset: 0x39
	private float _cooldownEndTime; //Field offset: 0x3C

	public VoiceChatBattleTokenUpdater(BattleModel battleModel, IRoomConnection battleRoomConnection, RoomConnectionInfo battleConnectionInfo) { }

	[AsyncStateMachine(typeof(<SendVoiceRoomTokenMessage>d__12))]
	private void SendVoiceRoomTokenMessage() { }

	public override void Update() { }

	private void UpdateVoiceRoomToken(BattleEOSModel eosServerModel) { }

	private void WaitForServerCredentialsUpdate(BattleEOSModel eosServerModel) { }

}

