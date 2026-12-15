namespace Game.Battle.VoiceChat;

public class VoiceChatBattleParticipantsDebugUpdater : IUpdater
{
	private readonly EosGlobalModel _eosGlobalModel; //Field offset: 0x10
	private readonly BattleCharacterSlotsModel _battleCharacterSlotsModel; //Field offset: 0x18
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x20
	private readonly VoiceChatBattleRoomModel _voiceChatBattleRoomModel; //Field offset: 0x28
	private readonly VoiceChatBattleDebugView _voiceChatBattleDebugView; //Field offset: 0x30
	private readonly UiContainersView _uiContainersView; //Field offset: 0x38
	private readonly Transform _baseParent; //Field offset: 0x40
	private readonly StringBuilder _stringBuilder; //Field offset: 0x48
	private readonly Dictionary<Int32, VoiceChatBattleParticipantDebugModel> _participantDebugModel; //Field offset: 0x50
	private bool _isActive; //Field offset: 0x58

	public VoiceChatBattleParticipantsDebugUpdater(EosGlobalModel eosGlobalModel, BattleModel battleModel, VoiceChatBattleDebugView voiceChatBattleDebugView, UiContainersView uiContainersView, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__10_0() { }

	private string GetNickname(VoiceChatBattleParticipantModel battleParticipantModel) { }

	public override void Update() { }

	private void UpdateAdditionalInfo() { }

	private void UpdateParticipantDebugInfo(VoiceChatBattleDebugModel voiceChatBattleDebugModel, VoiceChatBattleParticipantDebugModel participantDebugModel, VoiceChatBattleParticipantModel battleParticipantModel, VoiceChatBattleParticipantDebugView participantDebugView, string nickname) { }

	private void UpdateParticipantsInfo(VoiceChatBattleDebugModel voiceChatBattleDebugModel) { }

}

