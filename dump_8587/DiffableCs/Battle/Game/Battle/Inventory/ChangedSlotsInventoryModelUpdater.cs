namespace Game.Battle.Inventory;

public class ChangedSlotsInventoryModelUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private ChangedSlotsInventoryModel _model; //Field offset: 0x28

	public ChangedSlotsInventoryModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ChangedSlotsInventoryModelUpdater Init(IInventorySlotsModel slots, ChangedSlotsInventoryModel model, UpdaterPool updaterPool, IRegisterDisposable disposable) { }

	protected virtual void OnUpdate() { }

}

