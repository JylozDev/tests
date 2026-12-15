namespace Game.Global.VoiceChat;

public class VoiceChatJoinRoomsUpdater : IUpdater
{
	private const float _requestCooldown = 5; //Field offset: 0x0
	private const float _requestCooldownWhenNoConnection = 15; //Field offset: 0x0
	private const float _requestCooldownWhenManyParticipants = 30; //Field offset: 0x0
	private static readonly OnJoinRoomCallback _onJoinRoom; //Field offset: 0x0
	private readonly EosGlobalModel _eosGlobalModel; //Field offset: 0x10
	private readonly VoiceChatGlobalModel _voiceChatGlobalModel; //Field offset: 0x18
	private readonly RTCInterface _rtcInterface; //Field offset: 0x20

	private static VoiceChatJoinRoomsUpdater() { }

	public VoiceChatJoinRoomsUpdater(EosGlobalModel eosGlobalModel, VoiceChatGlobalModel voiceChatGlobalModel) { }

	private void JoinVoiceRoom(VoiceChatRoomModel roomModel) { }

	private static void OnJoinRoom(ref JoinRoomCallbackInfo data) { }

	public override void Update() { }

}

