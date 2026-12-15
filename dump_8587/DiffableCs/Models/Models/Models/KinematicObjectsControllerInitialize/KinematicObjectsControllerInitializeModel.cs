namespace Models.Models.KinematicObjectsControllerInitialize;

public class KinematicObjectsControllerInitializeModel
{
	private readonly KinematicObjectsControllerModel _model; //Field offset: 0x10
	private readonly List<KinematicObjectModel> _kinematicObjects; //Field offset: 0x18
	private readonly Dictionary<PhysicsBodyId, KinematicObjectModel> _bodyIdToKinematicObject; //Field offset: 0x20
	private readonly HashSet<PhysicsBodyId> _interactIgnoreBodiesContainer; //Field offset: 0x28
	private readonly Dictionary<Int32, DamageZoneModel> _kinematicObjectIndexToDamageZone; //Field offset: 0x30

	public KinematicObjectsControllerInitializeModel(KinematicObjectsControllerModel model, List<KinematicObjectModel> kinematicObjects, Dictionary<PhysicsBodyId, KinematicObjectModel> bodyIdToKinematicObject, HashSet<PhysicsBodyId> interactIgnoreBodiesContainer, Dictionary<Int32, DamageZoneModel> kinematicObjectIndexToDamageZone) { }

	private void InitializeCommon(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, KinematicObjectMovementStateDescription state) { }

	public void InitializeLocation(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel, KinematicObjectMovementStateDescription state) { }

	public void InitializePlot(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel, PlotSlotDescription plotSlotDescription, KinematicObjectMovementStateDescription state) { }

}

