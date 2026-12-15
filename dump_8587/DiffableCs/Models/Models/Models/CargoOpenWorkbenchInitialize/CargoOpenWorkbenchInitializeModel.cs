namespace Models.Models.CargoOpenWorkbenchInitialize;

public class CargoOpenWorkbenchInitializeModel
{
	private readonly CargoOpenWorkbenchModel _model; //Field offset: 0x10
	private readonly HashSet<PhysicsBodyId> _interactIgnoreBodyIds; //Field offset: 0x18
	private readonly CollidersIdData _collidersIdData; //Field offset: 0x20

	public CargoOpenWorkbenchInitializeModel(CargoOpenWorkbenchModel model, HashSet<PhysicsBodyId> interactIgnoreBodyIds, CollidersIdData collidersIdData) { }

	public void Initialize(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, OutbuildingSlotDescription outbuildingSlotDescription) { }

	private void InitializeModel(WorldEntitiesModel worldEntitiesModel, OutbuildingSlotDescription outbuildingSlotDescription) { }

	private void InitializePhysics(PhysicsSceneModel physicsSceneModel) { }

}

