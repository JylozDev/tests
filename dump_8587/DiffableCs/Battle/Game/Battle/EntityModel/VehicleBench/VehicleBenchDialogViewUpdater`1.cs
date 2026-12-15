namespace Game.Battle.EntityModel.VehicleBench;

public class VehicleBenchDialogViewUpdater : UpdaterPoolItem, IUpdater
{
	private BattleModel _battleModel; //Field offset: 0x0
	private PlotModel _plotModel; //Field offset: 0x0
	private VehicleBenchDialogView _uiView; //Field offset: 0x0
	private IVehicleBenchSlotModel[] _slots; //Field offset: 0x0
	private TPlotVehicleSlotDescription[] _plotVehicleSlotDescriptions; //Field offset: 0x0

	public VehicleBenchDialogViewUpdater`1() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public VehicleBenchDialogViewUpdater<TPlotVehicleSlotDescription> Init(BattleModel battleModel, PlotModel plotModel, VehicleBenchDialogView uiView, IVehicleBenchSlotModel[] slots, LocationGarageDescription<TPlotVehicleSlotDescription> vehicleGarage) { }

	protected virtual void OnUpdate() { }

}

