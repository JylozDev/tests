namespace Game.Global.VoiceChat;

public class VoiceChatDisconnectRoomsUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public VoiceChatDisconnectRoomsUpdater <>4__this; //Field offset: 0x10
		public VoiceChatRoomModel roomModel; //Field offset: 0x18

		public <>c__DisplayClass6_0() { }

		internal ulong <AddNotifyDisconnected>b__0() { }

	}

	private static readonly OnDisconnectedCallback _onNotifyDisconnected; //Field offset: 0x0
	private readonly EosGlobalModel _eosGlobalModel; //Field offset: 0x10
	private readonly VoiceChatGlobalModel _voiceChatGlobalModel; //Field offset: 0x18
	private readonly RTCInterface _rtcInterface; //Field offset: 0x20

	private static VoiceChatDisconnectRoomsUpdater() { }

	public VoiceChatDisconnectRoomsUpdater(EosGlobalModel eosGlobalModel, VoiceChatGlobalModel voiceChatGlobalModel) { }

	private void AddNotifyDisconnected(VoiceChatRoomModel roomModel) { }

	private static void OnNotifyDisconnected(ref DisconnectedCallbackInfo data) { }

	private void RemoveNotifyDisconnected(VoiceChatRoomModel roomModel) { }

	public override void Update() { }

}

