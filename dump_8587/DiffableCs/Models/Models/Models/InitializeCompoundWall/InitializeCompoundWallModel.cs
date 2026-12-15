namespace Models.Models.InitializeCompoundWall;

public class InitializeCompoundWallModel
{
	private readonly PlotModel _plotModel; //Field offset: 0x10
	private readonly IPrimitiveModel<CompoundWallDescription> _slotModel; //Field offset: 0x18
	private readonly DescriptionModel<LocationCompoundWallDescription> _descriptionModel; //Field offset: 0x20

	public InitializeCompoundWallModel(PlotModel plotModel, IPrimitiveModel<CompoundWallDescription> slotModel, DescriptionModel<LocationCompoundWallDescription> descriptionModel) { }

	public void Initialize(WorldEntitiesModel worldEntitiesModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, IReadOnlyDictionary<PlotKinematicObjectsControllerSlotDescription, HashSet`1<PhysicsBodyId>> kinematicsInteractIgnoreRigidBodies) { }

}

