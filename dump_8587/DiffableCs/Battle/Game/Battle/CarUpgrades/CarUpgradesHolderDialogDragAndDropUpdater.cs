namespace Game.Battle.CarUpgrades;

public class CarUpgradesHolderDialogDragAndDropUpdater : UpdaterPoolItem, IUpdater
{
	private InventoryDragAndDropModel _dragAndDropModel; //Field offset: 0x20
	private ItemMoveModel _itemMoveModel; //Field offset: 0x28
	private PlayerClientModel _playerClientModel; //Field offset: 0x30
	private NotificationError _notificationError; //Field offset: 0x38
	private PersonalNotificationModel _personalNotificationModel; //Field offset: 0x40
	private Dictionary<CarUpgradeDialogSlotView, CarUpgradeMoveContext> _itemMoveContexts; //Field offset: 0x48

	public CarUpgradesHolderDialogDragAndDropUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CarUpgradesHolderDialogDragAndDropUpdater Init(InventoryModels inventoryModels, PlayerClientModel playerClientModel, NotificationError notificationError, PersonalNotificationModel personalNotificationModel, Dictionary<CarUpgradeDialogSlotView, CarUpgradeMoveContext> itemMoveContexts) { }

	protected virtual void OnUpdate() { }

	private void UpdateSlot(CarUpgradeDialogSlotView slot, CarUpgradeMoveContext moveContext) { }

}

