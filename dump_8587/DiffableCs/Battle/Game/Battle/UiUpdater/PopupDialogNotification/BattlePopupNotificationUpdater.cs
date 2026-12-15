namespace Game.Battle.UiUpdater.PopupDialogNotification;

public class BattlePopupNotificationUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly IUpdater _updaters; //Field offset: 0x18
	private readonly IUpdater _popupNotificationDialogModelUpdater; //Field offset: 0x20

	public BattlePopupNotificationUpdater(GlobalModel globalModel, IBattleEntitiesModel battleEntitiesModel, INow now, LocalizationKeys localizationKeys, IRoomConnections roomConnections, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

