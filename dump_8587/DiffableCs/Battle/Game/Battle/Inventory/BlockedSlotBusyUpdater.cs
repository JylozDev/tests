namespace Game.Battle.Inventory;

public class BlockedSlotBusyUpdater : UpdaterPoolItem, IUpdater
{
	private IItemMoveContext _itemMoveContext; //Field offset: 0x20
	private BlockedSlotsModel _blockedSlotsModel; //Field offset: 0x28
	private InventoryIntention _inventoryIntention; //Field offset: 0x30
	private bool _isBlock; //Field offset: 0x38

	public BlockedSlotBusyUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public BlockedSlotBusyUpdater Init(BattleModel battleModel, IItemMoveContext itemMoveContext) { }

	protected virtual void OnUpdate() { }

	private void TryDispose() { }

}

