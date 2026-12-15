namespace Models.Models.PlotContainer;

public class PlotContainerInitializeModel
{
	private readonly PlotContainerModel _model; //Field offset: 0x10
	private readonly HashSet<PhysicsBodyId> _interactIgnoreBodyIds; //Field offset: 0x18
	private readonly CollidersIdData _collidersIdData; //Field offset: 0x20

	public PlotContainerInitializeModel(PlotContainerModel model, HashSet<PhysicsBodyId> interactIgnoreBodyIds, CollidersIdData collidersIdData) { }

	public void Initialize(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel) { }

	private void InitializeModel(WorldEntitiesModel worldEntitiesModel) { }

	private void InitializePhysics(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

}

