namespace Game.Battle.VoiceChat;

public class VoiceChatBattleDebugSpamRequestsUpdater : IUpdater
{
	private readonly EosGlobalModel _eosGlobalModel; //Field offset: 0x10
	private readonly RTCAudioInterface _audioInterface; //Field offset: 0x18
	private readonly VoiceChatBattleRoomModel _voiceChatBattleRoomModel; //Field offset: 0x20
	private readonly OnUpdateReceivingCallback _onUpdateReceiving; //Field offset: 0x28
	private readonly OnUpdateSendingCallback _onUpdateSending; //Field offset: 0x30
	private float _nextSpamTime; //Field offset: 0x38
	private bool _isSpamming; //Field offset: 0x3C
	private bool _isReceivingAudioEnabled; //Field offset: 0x3D
	private bool _isSendingAudioEnabled; //Field offset: 0x3E

	public VoiceChatBattleDebugSpamRequestsUpdater(EosGlobalModel eosGlobalModel, BattleModel battleModel) { }

	private void OnUpdateReceiving(ref UpdateReceivingCallbackInfo data) { }

	private void OnUpdateSending(ref UpdateSendingCallbackInfo data) { }

	private void RestoreState() { }

	private void SpamUpdateReceiving() { }

	private void SpamUpdateSending() { }

	public override void Update() { }

	private void UpdateReceiving(ProductUserId participantId, bool isAudioEnabled) { }

	private void UpdateSending(RTCAudioStatus audioStatus) { }

}

