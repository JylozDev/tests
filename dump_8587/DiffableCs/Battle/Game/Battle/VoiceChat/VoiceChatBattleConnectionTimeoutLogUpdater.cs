namespace Game.Battle.VoiceChat;

public class VoiceChatBattleConnectionTimeoutLogUpdater : IUpdater
{
	private static readonly TimeSpan _connectionTimeout; //Field offset: 0x0
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private bool _isLogged; //Field offset: 0x20
	private bool _isWaitingConnection; //Field offset: 0x21
	private float _startTime; //Field offset: 0x24

	private static VoiceChatBattleConnectionTimeoutLogUpdater() { }

	public VoiceChatBattleConnectionTimeoutLogUpdater(GlobalModel globalModel, BattleModel battleModel) { }

	public override void Update() { }

}

