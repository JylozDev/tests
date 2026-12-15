namespace Game.Battle.Inventory.RestrictedCells;

public class InventoryRestrictedShadowUpdater : UpdaterPoolItem, IUpdater
{
	private RestrictedCellsModel _restrictedCellsModel; //Field offset: 0x20
	private PooledLoadedComponentContent<Transform> _restrictedShadowPool; //Field offset: 0x28
	private IInventorySlotModel _inventorySlotModel; //Field offset: 0x30
	private IDisposableContent<Transform> _restrictedShadowContent; //Field offset: 0x38
	private Transform _parent; //Field offset: 0x40
	private bool _isActive; //Field offset: 0x48

	public InventoryRestrictedShadowUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	private void DisposeRestrictedShadow() { }

	private void GenerateRestrictedShadow() { }

	public InventoryRestrictedShadowUpdater Init(BattleModel battleModel, InventoryScreenContent inventoryScreenContent, IInventorySlotModel inventorySlotModel, Transform parent) { }

	protected virtual void OnUpdate() { }

}

