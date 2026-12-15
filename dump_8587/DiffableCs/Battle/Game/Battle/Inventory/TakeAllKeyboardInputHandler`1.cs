namespace Game.Battle.Inventory;

public class TakeAllKeyboardInputHandler : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x0

	public TakeAllKeyboardInputHandler`1() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public TakeAllKeyboardInputHandler<TInventoryModel> Init(BusySlotsModel busySlots, BattleActions actions, List<IInventoryItemMoveContext> itemMoveContexts, TInventoryModel currentInventoryModel, InventoryModels inventoryModels, PersonalNotificationModel personalNotificationModel, NotificationError notificationError, ExternalInventoryDialogView dialogView, PlayerClientModel playerClientModel, TooltipModel tooltipModel, TooltipMiniModel tooltipMiniModel, Camera uiCamera, IRevealContainerModel revealContainerModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable, SectorDescription sector) { }

	protected virtual void OnUpdate() { }

}

