namespace Game.Battle.VoiceChat;

public class VoiceChatBattleCacheParticipantSlotsUpdater : IUpdater
{
	private readonly BattleCharacterSlotsModel _battleCharacterSlotsModel; //Field offset: 0x10
	private readonly VoiceChatBattleRoomModel _voiceChatBattleRoomModel; //Field offset: 0x18

	public VoiceChatBattleCacheParticipantSlotsUpdater(BattleModel battleModel) { }

	public override void Update() { }

}

