namespace Game.Battle.Inventory;

public class InventoryCellCollectableUpdater : UpdaterPoolItem, IUpdater
{
	private GatherSettlementCollectionsModel _gatherSettlementCollectionsModel; //Field offset: 0x20
	private PooledLoadedComponentContent<Transform> _template; //Field offset: 0x28
	private IInventoryItemModel _inventoryItemModel; //Field offset: 0x30
	private Transform _compositeParent; //Field offset: 0x38
	private IDisposableContent<Transform> _disposableContent; //Field offset: 0x40
	private bool _needShow; //Field offset: 0x48

	public InventoryCellCollectableUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventoryCellCollectableUpdater Init(BattleModel battleModel, InventoryScreenContent inventoryScreenContent, IInventoryItemModel inventoryItemModel, Transform compositeParent) { }

	protected virtual void OnUpdate() { }

}

