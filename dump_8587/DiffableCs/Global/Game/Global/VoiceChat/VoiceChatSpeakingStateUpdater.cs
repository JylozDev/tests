namespace Game.Global.VoiceChat;

public class VoiceChatSpeakingStateUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		public VoiceChatSpeakingStateUpdater <>4__this; //Field offset: 0x10
		public VoiceChatRoomModel roomModel; //Field offset: 0x18

		public <>c__DisplayClass16_0() { }

		internal ulong <AddNotifyRoomBeforeJoin>b__0() { }

	}

	private readonly GameSettingsModel _gameSettingsModel; //Field offset: 0x10
	private readonly EosGlobalModel _eosGlobalModel; //Field offset: 0x18
	private readonly RTCInterface _rtcInterface; //Field offset: 0x20
	private readonly RTCAudioInterface _audioInterface; //Field offset: 0x28
	private readonly VoiceChatGlobalModel _voiceChatGlobalModel; //Field offset: 0x30
	private readonly ChatRestrictionModel _chatRestrictionModel; //Field offset: 0x38
	private readonly VoiceChatViewDescription _voiceChatViewDescription; //Field offset: 0x40
	private readonly Dictionary<VoiceChatRoomModel, Nullable`1<RTCAudioStatus>> _roomAudioStatuses; //Field offset: 0x48
	private readonly HashSet<VoiceChatRoomModel> _audioStatusProcessingRooms; //Field offset: 0x50
	private readonly Dictionary<VoiceChatRoomModel, Single> _roomVolumes; //Field offset: 0x58
	private readonly HashSet<VoiceChatRoomModel> _volumeProcessingRooms; //Field offset: 0x60
	private readonly OnRoomBeforeJoinCallback _onRoomBeforeJoin; //Field offset: 0x68
	private readonly OnUpdateSendingCallback _onUpdateSending; //Field offset: 0x70
	private readonly OnUpdateSendingVolumeCallback _onUpdateSendingVolume; //Field offset: 0x78

	public VoiceChatSpeakingStateUpdater(GlobalModel globalModel, VoiceChatViewDescription voiceChatViewDescription) { }

	private void AddNotifyRoomBeforeJoin(VoiceChatRoomModel roomModel) { }

	private RTCAudioStatus GetAudioStatus(VoiceChatRoomModel roomModel) { }

	private float GetVolume() { }

	private void OnRoomBeforeJoin(ref RoomBeforeJoinCallbackInfo data) { }

	private void OnUpdateSending(ref UpdateSendingCallbackInfo data) { }

	private void OnUpdateSendingVolume(ref UpdateSendingVolumeCallbackInfo data) { }

	private void RemoveNotifyRoomBeforeJoin(VoiceChatRoomModel roomModel) { }

	private void SendAudioStatus(VoiceChatRoomModel roomModel, RTCAudioStatus audioStatus) { }

	private void SendVolume(VoiceChatRoomModel roomModel, float volume) { }

	public override void Update() { }

	private void UpdateAudioStatus(VoiceChatRoomModel roomModel) { }

	private void UpdateVolume(VoiceChatRoomModel roomModel) { }

}

