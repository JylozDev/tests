namespace Game.Battle.Ui;

public class PlayerVoiceChatStatusViewUpdater : IUpdater
{
	private readonly GameSettingsModel _gameSettingsModel; //Field offset: 0x10
	private readonly EosGlobalModel _eosGlobalModel; //Field offset: 0x18
	private readonly VoiceChatBattleRoomModel _voiceChatBattleRoomModel; //Field offset: 0x20
	private readonly ChatRestrictionModel _chatRestrictionModel; //Field offset: 0x28
	private readonly EnumStateElement<VoiceChatStatus> _view; //Field offset: 0x30

	public PlayerVoiceChatStatusViewUpdater(GameSettingsModel gameSettingsModel, EosGlobalModel eosGlobalModel, VoiceChatBattleRoomModel voiceChatBattleRoomModel, ChatRestrictionModel chatRestrictionModel, EnumStateElement<VoiceChatStatus> view) { }

	public override void Update() { }

}

