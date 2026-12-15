namespace Game.Global.VoiceChat;

public class VoiceChatParticipantsAudioBufferUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public VoiceChatParticipantsAudioBufferUpdater <>4__this; //Field offset: 0x10
		public VoiceChatRoomModel roomModel; //Field offset: 0x18

		public <>c__DisplayClass6_0() { }

		internal ulong <AddNotifyAudioBeforeRender>b__0() { }

	}

	private readonly EosGlobalModel _eosGlobalModel; //Field offset: 0x10
	private readonly RTCAudioInterface _audioInterface; //Field offset: 0x18
	private readonly VoiceChatGlobalModel _voiceChatGlobalModel; //Field offset: 0x20
	private readonly OnAudioBeforeRenderCallback _onAudioBeforeRender; //Field offset: 0x28

	public VoiceChatParticipantsAudioBufferUpdater(EosGlobalModel eosGlobalModel, VoiceChatGlobalModel voiceChatGlobalModel) { }

	private void AddNotifyAudioBeforeRender(VoiceChatRoomModel roomModel) { }

	private void OnAudioBeforeRender(ref AudioBeforeRenderCallbackInfo data) { }

	private void RemoveNotifyAudioBeforeRender(VoiceChatRoomModel roomModel) { }

	public override void Update() { }

}

