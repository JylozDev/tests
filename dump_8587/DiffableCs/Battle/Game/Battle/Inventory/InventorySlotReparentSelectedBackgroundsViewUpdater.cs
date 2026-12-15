namespace Game.Battle.Inventory;

public class InventorySlotReparentSelectedBackgroundsViewUpdater : UpdaterPoolItem, IUpdater
{
	private InventorySelectedModel _inventorySelectedModel; //Field offset: 0x20
	private IComponentInstantiateContent<InventorySelectedView> _pool; //Field offset: 0x28
	private IItemMoveContext _itemMoveContext; //Field offset: 0x30
	private IInventoryModel _inventoryModel; //Field offset: 0x38
	private RectTransform _progressParent; //Field offset: 0x40
	private Transform _parentView; //Field offset: 0x48
	private IDisposableContent<InventorySelectedView> _selectedView; //Field offset: 0x50
	private bool _isVisible; //Field offset: 0x58

	public InventorySlotReparentSelectedBackgroundsViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	private IInventoryModel GetInventory(IItemMoveContext itemMoveContext) { }

	public InventorySlotReparentSelectedBackgroundsViewUpdater Init(BattleModel battleModel, BattleScreenContent battleScreenContent, IItemMoveContext itemMoveContext, IInventoryModel inventoryModel, RectTransform progressParent, Transform parentView) { }

	protected virtual void OnUpdate() { }

}

