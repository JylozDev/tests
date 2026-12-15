namespace Game.Battle.Inventory;

public class InventoryCellsBackgroundUpdater : UpdaterPoolItem, IUpdater
{
	private IInventoryModel _model; //Field offset: 0x20
	private ScrolledCellsUiView _view; //Field offset: 0x28
	private int _unlockedLines; //Field offset: 0x30
	private int _takeOnlyLines; //Field offset: 0x34

	public InventoryCellsBackgroundUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public InventoryCellsBackgroundUpdater Init(IInventoryModel model, ScrolledCellsUiView view) { }

	protected virtual void OnUpdate() { }

}

