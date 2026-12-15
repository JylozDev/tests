namespace Game.Battle.VoiceChat;

public class VoiceChatInputUpdater : IUpdater
{
	private readonly GameSettingsModel _gameSettings; //Field offset: 0x10
	private readonly EosGlobalModel _eosGlobalModel; //Field offset: 0x18
	private readonly InputModel _voiceChatInputModel; //Field offset: 0x20
	private readonly VoiceChatBattleRoomModel _voiceChatBattleRoomModel; //Field offset: 0x28
	private readonly ChatRestrictionModel _chatRestrictionModel; //Field offset: 0x30
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x38
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x40
	private readonly NotificationKeys _notificationKeys; //Field offset: 0x48
	private readonly Text<Int64> _restrictedText; //Field offset: 0x50
	private Nullable<VoiceChatMode> _voiceChatMode; //Field offset: 0x58
	private bool _isTriggered; //Field offset: 0x60

	public VoiceChatInputUpdater(GlobalModel globalModel, BattleModel battleModel, NotificationKeys notificationKeys) { }

	private void Unavailable(bool isTriggeredThisFrame, string text) { }

	public override void Update() { }

	private void UpdateInput() { }

	private void UpdateInputMode() { }

}

