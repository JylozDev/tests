namespace Game.Global.VoiceChat;

public class VoiceChatParticipantsUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public VoiceChatParticipantsUpdater <>4__this; //Field offset: 0x10
		public VoiceChatRoomModel roomModel; //Field offset: 0x18

		public <>c__DisplayClass6_0() { }

		internal ulong <AddNotifyParticipantStatusChanged>b__0() { }

	}

	private static readonly OnParticipantStatusChangedCallback _onParticipantStatusChanged; //Field offset: 0x0
	private readonly EosGlobalModel _eosGlobalModel; //Field offset: 0x10
	private readonly RTCInterface _rtcInterface; //Field offset: 0x18
	private readonly VoiceChatGlobalModel _voiceChatGlobalModel; //Field offset: 0x20

	private static VoiceChatParticipantsUpdater() { }

	public VoiceChatParticipantsUpdater(EosGlobalModel eosGlobalModel, VoiceChatGlobalModel voiceChatGlobalModel) { }

	private void AddNotifyParticipantStatusChanged(VoiceChatRoomModel roomModel) { }

	private static void OnParticipantStatusChanged(ref ParticipantStatusChangedCallbackInfo data) { }

	private void RemoveNotifyParticipantStatusChanged(VoiceChatRoomModel roomModel) { }

	public override void Update() { }

}

