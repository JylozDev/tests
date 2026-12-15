namespace Models.Models.KinematicObjectsControllerDestroy;

public class KinematicObjectsControllerDestroyModel
{
	private readonly KinematicObjectsControllerModel _model; //Field offset: 0x10
	private readonly List<KinematicObjectModel> _kinematicObjects; //Field offset: 0x18
	private readonly Dictionary<PhysicsBodyId, KinematicObjectModel> _bodyIdToKinematicObject; //Field offset: 0x20
	private readonly HashSet<PhysicsBodyId> _interactIgnoreBodiesContainer; //Field offset: 0x28
	private readonly Dictionary<Int32, DamageZoneModel> _kinematicObjectIndexToDamageZone; //Field offset: 0x30

	public KinematicObjectsControllerDestroyModel(KinematicObjectsControllerModel model, List<KinematicObjectModel> kinematicObjects, Dictionary<PhysicsBodyId, KinematicObjectModel> bodyIdToKinematicObject, HashSet<PhysicsBodyId> interactIgnoreBodiesContainer, Dictionary<Int32, DamageZoneModel> kinematicObjectIndexToDamageZone) { }

	private void DestroyCommon(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

	public void DestroyLocation(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel) { }

	public void DestroyPlot(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel) { }

}

