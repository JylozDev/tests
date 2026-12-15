namespace Game.Battle.Inventory;

public class ChangedSlotInventoryModelUpdater : UpdaterPoolItem, IUpdater
{
	private IInventorySlotModel _slotModel; //Field offset: 0x20
	private ChangedSlotsInventoryModel _model; //Field offset: 0x28
	private InventoryItemDescription _currentItem; //Field offset: 0x30
	private int _amount; //Field offset: 0x38

	public ChangedSlotInventoryModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ChangedSlotInventoryModelUpdater Init(IInventorySlotModel slotModel, ChangedSlotsInventoryModel model) { }

	protected virtual void OnUpdate() { }

}

