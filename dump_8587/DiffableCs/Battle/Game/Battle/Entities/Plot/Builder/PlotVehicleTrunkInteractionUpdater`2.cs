namespace Game.Battle.Entities.Plot.Builder;

public class PlotVehicleTrunkInteractionUpdater : IUpdater
{
	private readonly IPlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription> _plotVehicleModel; //Field offset: 0x0
	private readonly LocationVehicleSlotDescription<TPlotVehicleSlotDescription> _locationVehicleSlotDescription; //Field offset: 0x0
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x0
	private bool _hasTrunk; //Field offset: 0x0
	private bool _hasVehicle; //Field offset: 0x0
	private TVehicleDescription _vehicle; //Field offset: 0x0

	public PlotVehicleTrunkInteractionUpdater`2(IPlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription> plotVehicleModel, LocationVehicleSlotDescription<TPlotVehicleSlotDescription> locationVehicleSlotDescription, WorldEntitiesModel worldEntitiesModel, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__6_0() { }

	private void RemoveVehicleTrunkInteraction() { }

	public override void Update() { }

}

