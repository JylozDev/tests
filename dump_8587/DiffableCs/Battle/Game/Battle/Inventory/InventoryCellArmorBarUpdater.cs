namespace Game.Battle.Inventory;

public class InventoryCellArmorBarUpdater : UpdaterPoolItem, IUpdater
{
	private PooledLoadedComponentContent<SegmentedHealthBarView> _inventoryItemArmorView; //Field offset: 0x20
	private IInventoryItemModel _inventoryItemModel; //Field offset: 0x28
	private IAmmoModel _ammoModel; //Field offset: 0x30
	private IDisposableContent<SegmentedHealthBarView> _armorBarContent; //Field offset: 0x38

	public InventoryCellArmorBarUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventoryCellArmorBarUpdater Init(InventoryScreenContent inventoryScreenContent, IInventoryItemModel inventoryItemModel, IAmmoModel ammoModel, RectTransform compositeParent) { }

	protected virtual void OnUpdate() { }

}

