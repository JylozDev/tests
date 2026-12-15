namespace ClientCore.Builder;

public class PlotVehicleSlotCollidersUpdater : IClientUpdater
{
	private readonly IPlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription> _plotVehicleModel; //Field offset: 0x0
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x0
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x0
	private TVehicleDescription _description; //Field offset: 0x0
	private bool _hasColliders; //Field offset: 0x0

	public PlotVehicleSlotCollidersUpdater`2(IPlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription> plotVehicleModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

	public override void Update() { }

}

