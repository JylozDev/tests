namespace Game.Battle.Laptop.ShopBuy;

public class TraderCardCostUpdater : UpdaterPoolItem, IUpdater
{
	private TraderItemMoveContext _itemMoveContext; //Field offset: 0x20
	private InventoryItemCostView _view; //Field offset: 0x28
	private SettlementBonusModel _settlementBonusModel; //Field offset: 0x30
	private DirtyCashModel _dirtyCashModel; //Field offset: 0x38
	private CoinsModel _coinsModel; //Field offset: 0x40
	private BlockedSlotsModel _buyBlockedSlotsModel; //Field offset: 0x48
	private BlockedSlotsModel _lockedByVendorTree; //Field offset: 0x50
	private long _playerPublicId; //Field offset: 0x58
	private bool _isShow; //Field offset: 0x60
	private int _cost; //Field offset: 0x64
	private Nullable<Boolean> _enough; //Field offset: 0x68

	public TraderCardCostUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public TraderCardCostUpdater Init(BattleModel battleModel, TraderItemMoveContext itemMoveContext, InventoryItemCostView view) { }

	protected virtual void OnUpdate() { }

}

