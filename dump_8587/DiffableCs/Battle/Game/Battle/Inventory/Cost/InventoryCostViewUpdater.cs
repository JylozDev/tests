namespace Game.Battle.Inventory.Cost;

public class InventoryCostViewUpdater : UpdaterPoolItem, IUpdater
{
	private struct SlotSnapshot
	{
		public InventoryItemDescription Item; //Field offset: 0x0
		public int Stack; //Field offset: 0x8
		public int Ammo; //Field offset: 0xC
		public int Durability; //Field offset: 0x10
		public bool Revealed; //Field offset: 0x14
		public int Cost; //Field offset: 0x18

	}

	private IInventoryModel _inventoryModel; //Field offset: 0x20
	private TextLabel<Money> _totalCostView; //Field offset: 0x28
	private IRevealContainerModel _revealContainerModel; //Field offset: 0x30
	private Func<Boolean> _getIsVisible; //Field offset: 0x38
	private bool _isVisible; //Field offset: 0x40
	private SlotSnapshot[] _slotSnapshots; //Field offset: 0x48
	private int _totalCost; //Field offset: 0x50

	public InventoryCostViewUpdater() { }

	private SlotSnapshot BuildSnapshot(IInventorySlotModel slot) { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventoryCostViewUpdater Init(IInventoryModel inventoryModel, TextLabel<Money> totalCostView, IRevealContainerModel revealContainerModel, Func<Boolean> getIsVisible) { }

	private void InitSnapshots() { }

	protected virtual void OnUpdate() { }

	private bool RefreshSnapshots() { }

}

