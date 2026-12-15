namespace Game.Global.VoiceChat;

public class VoiceChatRoomNotificationsModel
{
	public ulong NotifyDisconnectedId; //Field offset: 0x10
	public ulong NotifyParticipantStatusChangedId; //Field offset: 0x18
	public ulong NotifyAudioBeforeRenderId; //Field offset: 0x20
	public ulong NotifyRoomBeforeJoinId; //Field offset: 0x28

	public VoiceChatRoomNotificationsModel() { }

}

