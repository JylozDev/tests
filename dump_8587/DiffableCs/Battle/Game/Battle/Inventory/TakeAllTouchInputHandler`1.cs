namespace Game.Battle.Inventory;

public class TakeAllTouchInputHandler : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x0

	public TakeAllTouchInputHandler`1() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public TakeAllTouchInputHandler<TCurrentInventoryModel> Init(BattleActions actions, List<IInventoryItemMoveContext> itemMoveContexts, TCurrentInventoryModel currentInventoryModel, InventoryModels inventoryModels, PersonalNotificationModel personalNotificationModel, NotificationError notificationError, ExternalInventoryDialogView dialogView, PlayerClientModel playerClientModel, TooltipModel tooltipModel, TooltipMiniModel tooltipMiniModel, IRevealContainerModel revealContainerModel, Camera uiCamera, UpdaterPool updaterPool, IRegisterDisposable registerDisposable, SectorDescription sector) { }

	protected virtual void OnUpdate() { }

}

