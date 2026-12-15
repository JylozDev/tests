namespace Game.Battle.Inventory;

public class ResetDialogByRaidLockUpdater : UpdaterPoolItem, IUpdater
{
	private InventoryDialogModel _inventoryDialogModel; //Field offset: 0x20
	private INow _now; //Field offset: 0x28
	private DefenseBlockPublicModel _defenseBlockPublicModel; //Field offset: 0x30

	public ResetDialogByRaidLockUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ResetDialogByRaidLockUpdater Init(InventoryDialogModel inventoryDialogModel, DefenseBlockPublicModel defenseBlockPublicModel, INow now) { }

	protected virtual void OnUpdate() { }

}

