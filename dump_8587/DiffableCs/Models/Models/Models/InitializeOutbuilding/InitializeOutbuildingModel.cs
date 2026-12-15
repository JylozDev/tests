namespace Models.Models.InitializeOutbuilding;

public class InitializeOutbuildingModel
{
	private readonly OutbuildingModel _model; //Field offset: 0x10
	private readonly OutbuildingSlotDescription _outbuildingSlotDescription; //Field offset: 0x18
	private readonly PlotModel _plotModel; //Field offset: 0x20

	public InitializeOutbuildingModel(OutbuildingModel model, OutbuildingSlotDescription outbuildingSlotDescription, PlotModel plotModel) { }

	public void Initialize(WorldEntitiesModel worldEntitiesModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, IReadOnlyDictionary<PlotKinematicObjectsControllerSlotDescription, HashSet`1<PhysicsBodyId>> kinematicsInteractIgnoreRigidBodies) { }

}

