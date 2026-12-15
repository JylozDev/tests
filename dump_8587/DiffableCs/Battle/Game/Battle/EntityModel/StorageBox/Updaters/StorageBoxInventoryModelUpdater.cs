namespace Game.Battle.EntityModel.StorageBox.Updaters;

public class StorageBoxInventoryModelUpdater : IUpdater
{
	private readonly IUpdater _changedSlotsInventoryModelUpdater; //Field offset: 0x10
	private readonly IUpdater _busySlotsModelUpdater; //Field offset: 0x18

	public StorageBoxInventoryModelUpdater(StorageBoxInventoryEntityModel entityModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

