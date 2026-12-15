namespace Game.Battle.Inventory;

public class InventoryCellsSlotUpdater : UpdaterPoolItem, IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass45_0
	{
		public IDisposableContent<InventoryItemAmmoView> itemSlotAmmoView; //Field offset: 0x10
		public InventoryCellsSlotUpdater <>4__this; //Field offset: 0x18

		public <>c__DisplayClass45_0() { }

		internal void <SetFilledState>b__3() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass45_1
	{
		public IDisposableContent<InventoryItemCountView> itemSlotCountView; //Field offset: 0x10
		public InventoryCellsSlotUpdater <>4__this; //Field offset: 0x18

		public <>c__DisplayClass45_1() { }

		internal void <SetFilledState>b__4() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass45_2
	{
		public IDisposableContent<InventoryItemCountView> itemSlotCountView; //Field offset: 0x10
		public InventoryCellsSlotUpdater <>4__this; //Field offset: 0x18

		public <>c__DisplayClass45_2() { }

		internal void <SetFilledState>b__5() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass45_3
	{
		public IDisposableContent<InventoryItemDurabilityView> itemSlotDurabilityView; //Field offset: 0x10
		public InventoryCellsSlotUpdater <>4__this; //Field offset: 0x18

		public <>c__DisplayClass45_3() { }

		internal void <SetFilledState>b__6() { }

	}

	private readonly InventorySlotDescription _description; //Field offset: 0x20
	private readonly List<IUpdater> _countOrAmmoUpdater; //Field offset: 0x28
	private readonly List<IUpdater> _durabilityUpdater; //Field offset: 0x30
	private BattleModel _battleModel; //Field offset: 0x38
	private InventoryScreenContent _inventoryScreenContent; //Field offset: 0x40
	private BattleScreenContent _battleScreenContent; //Field offset: 0x48
	private DraggableItemsModel _draggableItemsModel; //Field offset: 0x50
	private ClickableItemsModel _clickableItemsModel; //Field offset: 0x58
	private GlobalScreenContent _globalScreenContent; //Field offset: 0x60
	private IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x68
	private UpdaterPool _updaterPool; //Field offset: 0x70
	private IUpdater _iconUpdater; //Field offset: 0x78
	private IUpdater _costUpdater; //Field offset: 0x80
	private IUpdater _blockedUpdater; //Field offset: 0x88
	private IUpdater _cumulativeUpdater; //Field offset: 0x90
	private IUpdater _progressViewUpdater; //Field offset: 0x98
	private IUpdater _selectedViewUpdater; //Field offset: 0xA0
	private IUpdater _rareViewUpdater; //Field offset: 0xA8
	private IUpdater _highlightedItemUpdater; //Field offset: 0xB0
	private IUpdater _inventoryCellNeedShowArmorBarStateUpdater; //Field offset: 0xB8
	private IUpdater _inventoryCellArmorBarUpdater; //Field offset: 0xC0
	private IUpdater _collectionUpdater; //Field offset: 0xC8
	private IUpdater _inventoryRestrictedShadowUpdater; //Field offset: 0xD0
	private IUpdater _dirtyCashIncomeUpdater; //Field offset: 0xD8
	private IUpdater _cooldownUpdater; //Field offset: 0xE0
	private IUpdater _scrollToInventorySlotUpdater; //Field offset: 0xE8
	private IUpdater _traderNewNotificationUpdater; //Field offset: 0xF0
	private int _inventoryEntityId; //Field offset: 0xF8
	private ScrolledCellsUiView _view; //Field offset: 0x100
	private InventoryCellsSizeDescription _inventoryDescription; //Field offset: 0x108
	private CurrentInventoryModel _currentInventoryModel; //Field offset: 0x110
	private IItemMoveContext _itemMoveContext; //Field offset: 0x118
	private IInventoryModel _inventory; //Field offset: 0x120
	private IInventorySlotModel _slotModel; //Field offset: 0x128
	private InventoryItemDescription _currentItem; //Field offset: 0x130
	private IDisposableContent<InventoryCellsItemView> _disposableContent; //Field offset: 0x138
	private PlayerEntityModel _player; //Field offset: 0x140
	private IScreenModel _screenModel; //Field offset: 0x148
	private RegisterDisposable _disposable; //Field offset: 0x150
	private RegisterDisposable _slotDisposable; //Field offset: 0x158
	private bool _init; //Field offset: 0x160

	public InventoryCellsSlotUpdater() { }

	[CompilerGenerated]
	private void <SetFilledState>b__45_0() { }

	[CompilerGenerated]
	private void <SetFilledState>b__45_1() { }

	[CompilerGenerated]
	private void <SetFilledState>b__45_2() { }

	[CompilerGenerated]
	private void <SetFilledState>b__45_7() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventoryCellsSlotUpdater Init(BattleModel battleModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, InventoryScreenContent inventoryScreenContent, UpdaterPool updaterPool, ScrolledCellsUiView view, IInventoryItemMoveContext itemMoveContext, CurrentInventoryModel currentInventoryModel, int inventoryEntityId, IScreenModel screenModel) { }

	protected virtual void OnUpdate() { }

	private void SetEmptyState() { }

	private void SetFilledState() { }

}

