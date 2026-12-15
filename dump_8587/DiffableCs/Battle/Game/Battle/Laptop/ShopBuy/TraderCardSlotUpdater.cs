namespace Game.Battle.Laptop.ShopBuy;

public class TraderCardSlotUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private BattleModel _battleModel; //Field offset: 0x28
	private GlobalModel _globalModel; //Field offset: 0x30
	private BattleScreenContent _battleScreenContent; //Field offset: 0x38
	private GlobalScreenContent _globalScreenContent; //Field offset: 0x40
	private InventoryScreenContent _inventoryScreenContent; //Field offset: 0x48
	private UpdaterPool _updaterPool; //Field offset: 0x50
	private DraggableItemsModel _draggableItemsModel; //Field offset: 0x58
	private ClickableItemsModel _clickableItemsModel; //Field offset: 0x60
	private LaptopDialogModel _dialogModel; //Field offset: 0x68
	private TraderShowcaseView _view; //Field offset: 0x70
	private TraderItemMoveContext _itemMoveContext; //Field offset: 0x78
	private IInventorySlotModel _slotModel; //Field offset: 0x80
	private int _inventoryEntityId; //Field offset: 0x88
	private IDisposableContent<TraderCardView> _cardContent; //Field offset: 0x90
	private InventoryItemDescription _currentItem; //Field offset: 0x98
	private RegisterDisposable _itemDisposable; //Field offset: 0xA0
	private bool _wasInventoryLoaded; //Field offset: 0xA8

	public TraderCardSlotUpdater() { }

	private void AddCompositeViews(TraderCardView card) { }

	private void ClearItem() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	private int GetTierGroupIndex() { }

	public TraderCardSlotUpdater Init(BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, InventoryScreenContent inventoryScreenContent, UpdaterPool updaterPool, TraderShowcaseView view, TraderItemMoveContext itemMoveContext, int inventoryEntityId) { }

	protected virtual void OnUpdate() { }

	private void SetItem() { }

}

