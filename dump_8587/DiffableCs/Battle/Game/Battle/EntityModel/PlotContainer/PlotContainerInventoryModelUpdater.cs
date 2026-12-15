namespace Game.Battle.EntityModel.PlotContainer;

public class PlotContainerInventoryModelUpdater : IUpdater
{
	private readonly IUpdater _changedSlotsInventoryModelUpdater; //Field offset: 0x10
	private readonly IUpdater _busySlotsModelUpdater; //Field offset: 0x18

	public PlotContainerInventoryModelUpdater(PlotContainerInventoryEntityModel entityModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

