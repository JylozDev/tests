namespace Models.Models.CargoChargeWorkbenchInitialize;

public class CargoChargeWorkbenchInitializeModel
{
	private readonly CargoChargeWorkbenchModel _model; //Field offset: 0x10
	private readonly PlotSlotDescription _plotSlotDescription; //Field offset: 0x18
	private readonly HashSet<PhysicsBodyId> _interactIgnoreBodyIds; //Field offset: 0x20
	private readonly CollidersIdData _collidersIdData; //Field offset: 0x28

	public CargoChargeWorkbenchInitializeModel(CargoChargeWorkbenchModel model, PlotSlotDescription plotSlotDescription, HashSet<PhysicsBodyId> interactIgnoreBodyIds, CollidersIdData collidersIdData) { }

	public void Initialize(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, OutbuildingSlotDescription outbuildingSlotDescription) { }

	private void InitializeModel(WorldEntitiesModel worldEntitiesModel, OutbuildingSlotDescription outbuildingSlotDescription) { }

	private void InitializePhysics(PhysicsSceneModel physicsSceneModel) { }

}

