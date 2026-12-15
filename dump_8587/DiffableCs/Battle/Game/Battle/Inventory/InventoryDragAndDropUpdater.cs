namespace Game.Battle.Inventory;

public class InventoryDragAndDropUpdater : UpdaterPoolItem, IUpdater
{
	private InventoryDragAndDropModel _model; //Field offset: 0x20

	public InventoryDragAndDropUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventoryDragAndDropUpdater Init(InventoryDragAndDropModel model) { }

	protected virtual void OnUpdate() { }

}

