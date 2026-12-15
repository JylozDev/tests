namespace Game.Battle.Inventory;

public class ItemSlotCostUpdater : UpdaterPoolItem, IUpdater
{
	private BattleModel _battleModel; //Field offset: 0x20
	private PooledLoadedComponentContent<InventoryItemCostView> _inventoryItemCostView; //Field offset: 0x28
	private SettlementBonusModel _settlementBonusModel; //Field offset: 0x30
	private DirtyCashModel _dirtyCashModel; //Field offset: 0x38
	private IItemMoveContext _itemMoveContext; //Field offset: 0x40
	private bool _isBuyer; //Field offset: 0x48
	private long _playerPublicId; //Field offset: 0x50
	private IDisposableContent<InventoryItemCostView> _viewContent; //Field offset: 0x58
	private InventoryItemCostView _view; //Field offset: 0x60
	private CoinsModel _coinsModel; //Field offset: 0x68
	private BlockedSlotsModel _buyBlockedSlotsModel; //Field offset: 0x70
	private BlockedSlotsModel _lockedTraderItemByVendorTree; //Field offset: 0x78
	private bool _isShow; //Field offset: 0x80
	private int _cost; //Field offset: 0x84
	private Nullable<Boolean> _enough; //Field offset: 0x88

	public ItemSlotCostUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ItemSlotCostUpdater Init(BattleModel battleModel, InventoryScreenContent inventoryScreenContent, IItemMoveContext itemMoveContext, bool isBuyer, long playerPublicId, RectTransform compositeParent) { }

	protected virtual void OnUpdate() { }

}

