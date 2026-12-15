namespace Game.Battle.Inventory;

public class CheckRoleUseInventoryUpdater : UpdaterPoolItem, IUpdater
{
	private InventoryDialogModel _inventoryDialogModel; //Field offset: 0x20
	private IPrimitiveModel<PlayerRoleDescription> _role; //Field offset: 0x28

	public CheckRoleUseInventoryUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CheckRoleUseInventoryUpdater Init(InventoryDialogModel inventoryDialogModel, IPrimitiveModel<PlayerRoleDescription> role) { }

	protected virtual void OnUpdate() { }

}

