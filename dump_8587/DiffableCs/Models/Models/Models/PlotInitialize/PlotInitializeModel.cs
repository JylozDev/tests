namespace Models.Models.PlotInitialize;

public class PlotInitializeModel
{
	private readonly PlotModel _plotModel; //Field offset: 0x10

	public PlotInitializeModel(PlotModel plotModel) { }

	public void Initialize(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel, IReadOnlyDictionary<PlotKinematicObjectsControllerSlotDescription, HashSet`1<PhysicsBodyId>> kinematicsInteractIgnoreRigidBodies) { }

	private void InitializeModel(WorldEntitiesModel worldEntitiesModel) { }

}

