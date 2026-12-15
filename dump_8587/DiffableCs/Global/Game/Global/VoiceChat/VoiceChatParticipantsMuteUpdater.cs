namespace Game.Global.VoiceChat;

public class VoiceChatParticipantsMuteUpdater : IUpdater
{
	private const float _updateReceivingCooldown = 2,5; //Field offset: 0x0
	private readonly EosGlobalModel _eosGlobalModel; //Field offset: 0x10
	private readonly RTCAudioInterface _audioInterface; //Field offset: 0x18
	private readonly VoiceChatGlobalModel _voiceChatGlobalModel; //Field offset: 0x20
	private readonly Dictionary<VoiceChatRoomModel, HashSet`1<ProductUserId>> _receivingMuted; //Field offset: 0x28
	private readonly Dictionary<VoiceChatRoomModel, HashSet`1<ProductUserId>> _receivingProcessing; //Field offset: 0x30
	private readonly List<ProductUserId> _leftParticipantIds; //Field offset: 0x38
	private readonly OnUpdateReceivingCallback _onUpdateReceiving; //Field offset: 0x40
	private float _nextReceivingDisableTime; //Field offset: 0x48

	public VoiceChatParticipantsMuteUpdater(EosGlobalModel eosGlobalModel, VoiceChatGlobalModel voiceChatGlobalModel) { }

	private void OnUpdateReceiving(ref UpdateReceivingCallbackInfo data) { }

	private void RemoveLeftParticipants(VoiceChatRoomModel roomModel, HashSet<ProductUserId> receivingMuted) { }

	public override void Update() { }

	private void UpdateReceiving(VoiceChatRoomModel roomModel, HashSet<ProductUserId> receivingMuted, HashSet<ProductUserId> receivingProcessing) { }

}

