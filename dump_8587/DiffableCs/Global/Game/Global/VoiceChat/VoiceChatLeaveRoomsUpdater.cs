namespace Game.Global.VoiceChat;

public class VoiceChatLeaveRoomsUpdater : IUpdater
{
	private const float _requestCooldown = 5; //Field offset: 0x0
	private static readonly OnLeaveRoomCallback _onLeaveRoom; //Field offset: 0x0
	private readonly EosGlobalModel _eosGlobalModel; //Field offset: 0x10
	private readonly VoiceChatGlobalModel _voiceChatGlobalModel; //Field offset: 0x18
	private readonly RTCInterface _rtcInterface; //Field offset: 0x20

	private static VoiceChatLeaveRoomsUpdater() { }

	public VoiceChatLeaveRoomsUpdater(EosGlobalModel eosGlobalModel, VoiceChatGlobalModel voiceChatGlobalModel) { }

	private void LeaveVoiceRoom(VoiceChatRoomModel roomModel) { }

	private static void OnLeaveRoom(ref LeaveRoomCallbackInfo data) { }

	public override void Update() { }

}

