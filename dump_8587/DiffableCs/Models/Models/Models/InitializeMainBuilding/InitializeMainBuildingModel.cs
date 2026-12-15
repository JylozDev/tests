namespace Models.Models.InitializeMainBuilding;

public class InitializeMainBuildingModel
{
	private readonly PlotModel _plotModel; //Field offset: 0x10
	private readonly IPrimitiveModel<MainBuildingDescription> _slotModel; //Field offset: 0x18
	private readonly DescriptionModel<LocationMainBuildingDescription> _descriptionModel; //Field offset: 0x20
	private readonly MainBuildingData _data; //Field offset: 0x28
	private readonly Dictionary<PlotContainerDescription, PlotContainerModel> _plotContainers; //Field offset: 0x30

	public InitializeMainBuildingModel(PlotModel plotModel, IPrimitiveModel<MainBuildingDescription> slotModel, DescriptionModel<LocationMainBuildingDescription> descriptionModel, MainBuildingData data, Dictionary<PlotContainerDescription, PlotContainerModel> plotContainers) { }

	public void Initialize(WorldEntitiesModel worldEntitiesModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, IReadOnlyDictionary<PlotKinematicObjectsControllerSlotDescription, HashSet`1<PhysicsBodyId>> kinematicsInteractIgnoreRigidBodies) { }

}

