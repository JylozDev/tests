namespace Game.Battle.CollectionDialog;

public class ChipsInventoryModelUpdater : UpdaterPoolItem, IUpdater
{
	private ChipsInventoryModel _inventoryModel; //Field offset: 0x20
	private int _previousValue; //Field offset: 0x28

	public ChipsInventoryModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ChipsInventoryModelUpdater Init(ChipsInventoryModel inventoryModel) { }

	protected virtual void OnUpdate() { }

}

