namespace Game.Battle.Ui;

public class TouchVoiceChatButtonViewUpdater : IUpdater
{
	private readonly GameSettingsModel _gameSettings; //Field offset: 0x10
	private readonly EosGlobalModel _eosGlobalModel; //Field offset: 0x18
	private readonly ChatRestrictionModel _chatRestrictionModel; //Field offset: 0x20
	private readonly VoiceChatBattleRoomModel _voiceChatBattleRoom; //Field offset: 0x28
	private readonly TouchVoiceChatButtonView _buttonView; //Field offset: 0x30

	public TouchVoiceChatButtonViewUpdater(GlobalModel globalModel, BattleModel battleModel, TouchUiView view) { }

	public override void Update() { }

}

