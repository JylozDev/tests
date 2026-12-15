namespace Game.Global.VoiceChat;

public class VoiceChatGlobalModel
{
	public readonly HashSet<VoiceChatRoomModel> ActiveRooms; //Field offset: 0x10
	public readonly HashSet<VoiceChatRoomModel> RoomsToAdd; //Field offset: 0x18
	public readonly HashSet<VoiceChatRoomModel> RoomsToRemove; //Field offset: 0x20

	public VoiceChatGlobalModel() { }

	public void Add(VoiceChatRoomModel roomModel) { }

	public void Remove(VoiceChatRoomModel roomModel) { }

}

