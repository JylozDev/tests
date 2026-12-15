namespace Game.Battle.Inventory.Reveal;

internal class InventoryCellsRevealSlotUpdater : UpdaterPoolItem, IUpdater
{
	private enum RevealState : int
	{
		Close = 0,
		Scan = 1,
		Preview = 2,
		Open = 3,
	}

	private IRevealContainerModel _model; //Field offset: 0x20
	private InventoryRevealViewDescriptions _viewDescriptions; //Field offset: 0x28
	private ScrolledCellsUiView _inventoryView; //Field offset: 0x30
	private GameObject _uiSoundObject; //Field offset: 0x38
	private PooledLoadedComponentContent<InventoryCellsRevealView> _templateContent; //Field offset: 0x40
	private IInventoryItemMoveContext _context; //Field offset: 0x48
	private IInventoryItemModel _inventorySlotModel; //Field offset: 0x50
	private int _slotIndex; //Field offset: 0x58
	private InventoryCellsSizeDescription _inventoryCellsSizeDescription; //Field offset: 0x60
	private InventoryItemViewDescriptions _inventoryItemViewDescriptions; //Field offset: 0x68
	private IDisposableContent<InventoryCellsRevealView> _content; //Field offset: 0x70
	private InventoryItemDescription _currentItem; //Field offset: 0x78
	private RevealState _state; //Field offset: 0x80
	private float _scanDuration; //Field offset: 0x84
	private Nullable<Single> _shineDuration; //Field offset: 0x88
	private Nullable<Single> _iconRevealDuration; //Field offset: 0x90
	private float _scanEndTime; //Field offset: 0x98
	private float _shineEndTime; //Field offset: 0x9C
	private float _iconRevealEndTime; //Field offset: 0xA0

	public InventoryCellsRevealSlotUpdater() { }

	private bool CheckCurrentItemChanged() { }

	private bool CheckOpenState() { }

	private override void Core.Updater.IUpdater.Update() { }

	private void CreateView() { }

	protected virtual void Dispose() { }

	public InventoryCellsRevealSlotUpdater Init(IRevealContainerModel model, IInventoryItemMoveContext context, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, InventoryScreenContent inventoryScreenContent, ScrolledCellsUiView inventoryView) { }

	protected virtual void OnUpdate() { }

	private void ResetViewContent() { }

	private void SetCorrectSize(InventoryCellsRevealView item) { }

}

