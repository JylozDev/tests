namespace Game.Battle.Inventory;

public class InventorySlotBlockedUpdater : UpdaterPoolItem, IUpdater
{
	private BattleModel _battleModel; //Field offset: 0x20
	private SlotBlockedView _blockedView; //Field offset: 0x28
	private SlotLockedView _lockedView; //Field offset: 0x30
	private DraggableItemView _draggableItemView; //Field offset: 0x38
	private PointerButtonView _pointerButtonView; //Field offset: 0x40
	private IItemMoveContext _itemMoveContext; //Field offset: 0x48
	private IPocketsModel _pocketsModel; //Field offset: 0x50
	private BlockedSlotsModel _blockedSlotsModel; //Field offset: 0x58
	private InventoryDragAndDropModel _inventoryDragAndDropModel; //Field offset: 0x60
	private BlockedSlotsModel _buyBlockedSlotsModel; //Field offset: 0x68
	private BlockedSlotsModel _lockedTraderItemByLocationTier; //Field offset: 0x70
	private BlockedSlotsModel _lockedTraderItemByVendorTree; //Field offset: 0x78
	private Nullable<Boolean> _isInteractable; //Field offset: 0x80
	private Nullable<Boolean> _isDraggable; //Field offset: 0x82
	private Nullable<Boolean> _showBlocked; //Field offset: 0x84
	private Nullable<Boolean> _isLocked; //Field offset: 0x86
	private Nullable<Boolean> _isBeltEquipped; //Field offset: 0x88
	private LockType _lockType; //Field offset: 0x8C

	public InventorySlotBlockedUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventorySlotBlockedUpdater Init(BattleModel battleModel, IItemMoveContext itemMoveContext, SlotBlockedView blockedView, SlotLockedView lockedView, DraggableItemView draggableItemView, PointerButtonView pointerButtonView) { }

	protected virtual void OnUpdate() { }

}

