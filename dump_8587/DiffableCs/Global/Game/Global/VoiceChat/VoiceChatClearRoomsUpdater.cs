namespace Game.Global.VoiceChat;

public class VoiceChatClearRoomsUpdater : IUpdater
{
	private readonly VoiceChatGlobalModel _voiceChatGlobalModel; //Field offset: 0x10
	private readonly HashSet<VoiceChatRoomModel> _roomsToClear; //Field offset: 0x18

	public VoiceChatClearRoomsUpdater(VoiceChatGlobalModel voiceChatGlobalModel) { }

	private void ClearRoomsToAdd() { }

	private void ClearRoomsToRemove() { }

	public override void Update() { }

}

