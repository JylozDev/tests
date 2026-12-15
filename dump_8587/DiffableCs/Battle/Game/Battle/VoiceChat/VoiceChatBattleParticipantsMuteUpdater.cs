namespace Game.Battle.VoiceChat;

public class VoiceChatBattleParticipantsMuteUpdater : IUpdater
{
	private readonly BlackListModel _blackListModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly VoiceChatBattleRoomModel _voiceChatBattleRoomModel; //Field offset: 0x20
	private readonly BattleCharacterSlotsModel _battleCharacterSlotsModel; //Field offset: 0x28
	private readonly VoiceChatViewDescription _voiceChatViewDescription; //Field offset: 0x30
	private readonly BattleModeDescription _battleMode; //Field offset: 0x38

	public VoiceChatBattleParticipantsMuteUpdater(BlackListModel blackListModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleModeDescription battleMode) { }

	private bool IsMuted(BattleCharacterSlotModel slotModel) { }

	public override void Update() { }

}

