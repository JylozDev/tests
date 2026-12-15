namespace Game.Battle.VoiceChat;

public class VoiceChatBattleRoomModel : VoiceChatRoomModel
{

	public VoiceChatBattleRoomModel(string roomName) { }

	public virtual VoiceChatRoomParticipantModel CreateParticipantModel(ProductUserId productUserId) { }

}

