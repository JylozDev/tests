namespace Game.Battle.Inventory.HighlightedItems;

public class HighlightedItemUpdater : UpdaterPoolItem, IUpdater
{
	private HighlightedItemsModel _highlightedItemsModel; //Field offset: 0x20
	private PooledLoadedComponentContent<InventorySelectedView> _pool; //Field offset: 0x28
	private IInventorySlotModel _inventorySlotModel; //Field offset: 0x30
	private Transform _parent; //Field offset: 0x38
	private IDisposableContent<InventorySelectedView> _selectedView; //Field offset: 0x40
	private bool _isHighlighted; //Field offset: 0x48

	public HighlightedItemUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public HighlightedItemUpdater Init(BattleModel battleModel, BattleScreenContent battleScreenContent, IInventorySlotModel inventorySlotModel, Transform parent) { }

	protected virtual void OnUpdate() { }

}

