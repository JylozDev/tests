namespace Game.Battle.Laptop.ShopBuy;

public class TraderCardStateUpdater : UpdaterPoolItem, IUpdater
{
	private BattleModel _battleModel; //Field offset: 0x20
	private GlobalModel _globalModel; //Field offset: 0x28
	private TraderItemMoveContext _itemMoveContext; //Field offset: 0x30
	private TraderCardView _view; //Field offset: 0x38
	private BlockedSlotsModel _blockedSlotsModel; //Field offset: 0x40
	private BlockedSlotsModel _buyBlockedSlotsModel; //Field offset: 0x48
	private InventoryDragAndDropModel _dragAndDropModel; //Field offset: 0x50
	private DirtyCashModel _dirtyCashModel; //Field offset: 0x58
	private RealmVersion _realmVersion; //Field offset: 0x60
	private Nullable<TraderCardState> _state; //Field offset: 0x64
	private Nullable<Boolean> _isDraggable; //Field offset: 0x6C
	private VendorTreeNodeDescription _unlockPriceNode; //Field offset: 0x70
	private Nullable<Boolean> _hasEnoughPrice; //Field offset: 0x78

	public TraderCardStateUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public TraderCardStateUpdater Init(BattleModel battleModel, GlobalModel globalModel, TraderItemMoveContext itemMoveContext, TraderCardView view) { }

	protected virtual void OnUpdate() { }

	private void UpdateUnlockPrice(VendorTreeNodeDescription node) { }

}

