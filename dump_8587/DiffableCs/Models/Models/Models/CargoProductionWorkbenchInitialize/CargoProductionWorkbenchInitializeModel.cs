namespace Models.Models.CargoProductionWorkbenchInitialize;

public class CargoProductionWorkbenchInitializeModel
{
	private readonly CargoProductionWorkbenchModel _model; //Field offset: 0x10
	private readonly HashSet<PhysicsBodyId> _interactIgnoreBodyIds; //Field offset: 0x18
	private readonly CollidersIdData _collidersIdData; //Field offset: 0x20

	public CargoProductionWorkbenchInitializeModel(CargoProductionWorkbenchModel model, HashSet<PhysicsBodyId> interactIgnoreBodyIds, CollidersIdData collidersIdData) { }

	private void InitializePhysics(PhysicsSceneModel physicsSceneModel) { }

	public void InitializePlot(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PlotSlotDescription plotSlot, OutbuildingSlotDescription outbuildingSlot) { }

}

