namespace Game.Battle.Inventory;

public class InventoryDropAreaViewUpdater : UpdaterPoolItem, IUpdater
{
	private DropAreaView _dropAreaView; //Field offset: 0x20
	private InventoryDragAndDropModel _model; //Field offset: 0x28
	private bool _wasDragStarted; //Field offset: 0x30

	public InventoryDropAreaViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventoryDropAreaViewUpdater Init(DropAreaView dropAreaView, InventoryDragAndDropModel model) { }

	protected virtual void OnUpdate() { }

}

