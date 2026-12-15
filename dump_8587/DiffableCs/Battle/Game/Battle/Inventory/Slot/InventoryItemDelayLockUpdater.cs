namespace Game.Battle.Inventory.Slot;

public class InventoryItemDelayLockUpdater : UpdaterPoolItem, IUpdater
{
	private IEquipSlotModel _equipSlotModel; //Field offset: 0x20
	private EquipSlotsDelaysModel _equipSlotsDelaysModel; //Field offset: 0x28
	private INow _now; //Field offset: 0x30
	private InventoryItemDelayLockView _view; //Field offset: 0x38

	public InventoryItemDelayLockUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventoryItemDelayLockUpdater Init(IEquipSlotModel equipSlotModel, EquipSlotsDelaysModel equipSlotsDelaysModel, INow now, InventoryItemDelayLockView view) { }

	protected virtual void OnUpdate() { }

}

