namespace Game.Battle.VoiceChat;

public class VoiceChatBattleParticipantsPositionUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly BattleCharacterSlotsModel _battleCharacterSlotsModel; //Field offset: 0x18
	private readonly VoiceChatBattleRoomModel _voiceChatBattleRoomModel; //Field offset: 0x20

	public VoiceChatBattleParticipantsPositionUpdater(BattleModel battleModel) { }

	public override void Update() { }

	private void UpdateParticipantPositions() { }

}

