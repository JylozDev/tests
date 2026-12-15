namespace Game.Battle.Inventory;

internal class InventorySlotCumulativeUpdater : UpdaterPoolItem, IUpdater
{
	private PooledLoadedComponentContent<InventoryItemCumulativeView> _inventoryItemCumulativeView; //Field offset: 0x20
	private IInventoryItemModel _itemModel; //Field offset: 0x28
	private ICumulativePointsModel _slotModelCumulativePointsModel; //Field offset: 0x30
	private IDisposableContent<InventoryItemCumulativeView> _itemSlotCumulativeViewContent; //Field offset: 0x38
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"current", "max"})]
	private ValueTuple<Int32, Int32> _data; //Field offset: 0x40

	public InventorySlotCumulativeUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventorySlotCumulativeUpdater Init(InventoryScreenContent inventoryScreenContent, IInventoryItemModel itemModel, ICumulativePointsModel slotModelCumulativePointsModel, RectTransform compositeParent) { }

	protected virtual void OnUpdate() { }

}

