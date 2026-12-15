namespace Game.Battle.Inventory;

public class BusySlotsModelUpdater : UpdaterPoolItem, IUpdater
{
	private ChangedSlotsInventoryModel _changedSlotsModel; //Field offset: 0x20
	private BusySlotsModel _busySlotsModel; //Field offset: 0x28

	public BusySlotsModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public BusySlotsModelUpdater Init(ChangedSlotsInventoryModel changedSlotsModel, BusySlotsModel busySlotsModel) { }

	protected virtual void OnUpdate() { }

}

