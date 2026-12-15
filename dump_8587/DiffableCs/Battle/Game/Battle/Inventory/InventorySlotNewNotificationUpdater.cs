namespace Game.Battle.Inventory;

public class InventorySlotNewNotificationUpdater : UpdaterPoolItem, IUpdater
{
	private BattleModel _battleModel; //Field offset: 0x20
	private IItemMoveContext _itemMoveContext; //Field offset: 0x28
	private NewAvailableItemsModel _newAvailableItemsModel; //Field offset: 0x30
	private IInventorySlotModel _slotModel; //Field offset: 0x38
	private InventorySelectedModel _inventorySelectedModel; //Field offset: 0x40
	private NewContentIndicatorView _newContentIndicatorView; //Field offset: 0x48
	private PointerButtonView _pointerButtonView; //Field offset: 0x50
	private InventoryItemDescription _inventoryItemDescription; //Field offset: 0x58
	private bool _hasNewNotification; //Field offset: 0x60

	public InventorySlotNewNotificationUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventorySlotNewNotificationUpdater Init(BattleModel battleModel, IItemMoveContext itemMoveContext, IInventorySlotModel slotModel, NewContentIndicatorView newContentIndicatorView, PointerButtonView pointerButtonView) { }

	protected virtual void OnUpdate() { }

}

