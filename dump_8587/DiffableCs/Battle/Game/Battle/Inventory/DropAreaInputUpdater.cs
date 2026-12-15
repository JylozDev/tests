namespace Game.Battle.Inventory;

public class DropAreaInputUpdater : UpdaterPoolItem, IUpdater
{
	private ScrolledCellsUiView _inventoryCellsUiView; //Field offset: 0x20
	private InventoryDragAndDropModel _inventoryDragModel; //Field offset: 0x28
	private PlayerClientModel _playerClientModel; //Field offset: 0x30
	private List<IInventoryItemMoveContext> _itemMoveContexts; //Field offset: 0x38
	private IInventoryModel _inventoryModel; //Field offset: 0x40
	private BattleActions _battleActions; //Field offset: 0x48
	private InventorySelectedModel _inventorySelectedModel; //Field offset: 0x50
	private ItemSplitModel _itemSplitModel; //Field offset: 0x58
	private UseItemsRule _useItemsRule; //Field offset: 0x60
	private PersonalNotificationModel _personalNotificationModel; //Field offset: 0x68
	private NotificationError _notificationError; //Field offset: 0x70
	private TooltipModel _tooltipModel; //Field offset: 0x78
	private TooltipMiniModel _tooltipMiniModel; //Field offset: 0x80
	private Camera _uiCamera; //Field offset: 0x88
	private ShopSplitModel _shopSplitModel; //Field offset: 0x90
	private ItemMoveModel _itemMoveModel; //Field offset: 0x98

	public DropAreaInputUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	private ValueTuple<Int32, Int32> GetSlotCoordinates(DropAreaView dropAreaView) { }

	public DropAreaInputUpdater Init(InventoryModels inventoryModels, PlayerClientModel playerClientModel, List<IInventoryItemMoveContext> itemMoveContexts, IInventoryModel inventoryModel, ScrolledCellsUiView inventoryCellsUiView, BattleActions battleActions, PersonalNotificationModel personalNotificationModel, NotificationError notificationError, TooltipModel tooltipModel, TooltipMiniModel tooltipMiniModel, Camera uiCamera) { }

	private bool IsSlotsOccupiedByItemWithCoordinates(int x, int y, out IItemMoveContext toContext) { }

	private bool IsSplitAction(IItemMoveContext toContext) { }

	protected virtual void OnUpdate() { }

}

