namespace Game.Battle.Inventory;

public class InventoryDragAndDropEmptyResetUpdater : UpdaterPoolItem, IUpdater
{
	private InventoryDragAndDropModel _model; //Field offset: 0x20

	public InventoryDragAndDropEmptyResetUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventoryDragAndDropEmptyResetUpdater Init(InventoryDragAndDropModel model) { }

	protected virtual void OnUpdate() { }

}

