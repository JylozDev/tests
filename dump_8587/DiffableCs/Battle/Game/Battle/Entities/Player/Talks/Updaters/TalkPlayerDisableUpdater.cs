namespace Game.Battle.Entities.Player.Talks.Updaters;

public class TalkPlayerDisableUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly TalkDialogModel _talkDialogModel; //Field offset: 0x18
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x20
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x28
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x30
	[CanBeNull]
	private readonly VigilantNpcModel _vigilantNpcModel; //Field offset: 0x38
	private int _health; //Field offset: 0x40
	private bool _closing; //Field offset: 0x44

	internal TalkPlayerDisableUpdater(BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent) { }

	private void CloseWithNotification(LocalizedString localizedString) { }

	private bool NpcDisabled(VigilantNpcModel vigilantNpcModel) { }

	public override void Update() { }

}

