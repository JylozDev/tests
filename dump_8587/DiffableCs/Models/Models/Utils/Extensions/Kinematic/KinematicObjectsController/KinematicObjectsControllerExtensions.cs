namespace Models.Utils.Extensions.Kinematic.KinematicObjectsController;

public static class KinematicObjectsControllerExtensions
{

	private static void AwakeDamageZonesNonStaticContacts(IReadOnlyDictionary<Int32, DamageZoneModel> kinematicObjectIndexToDamageZone, int kinematicObjectIndex, PhysicsSceneModel physicsSceneModel) { }

	public static void InstantTransitionToState(KinematicObjectsControllerModel kinematicObjectsController, KinematicObjectMovementStateDescription state, PhysicsSceneModel physicsSceneModel, HashSet<Int32> movedEntities) { }

	public static void Move(int entityId, long now, KinematicObjectsControllerDescription description, IReadOnlyList<KinematicObjectModel> kinematicObjects, IReadOnlyDictionary<Int32, DamageZoneModel> kinematicObjectIndexToDamageZone, KinematicObjectMovementStateDescription state, long stateTransitionEndTs, PhysicsSceneModel physicsSceneModel, HashSet<Int32> movedEntities, float dt) { }

	public static void ResetDataToDefault(KinematicObjectsControllerModel kinematicObjectsControllerModel) { }

	public static void RevertMovementState(long now, KinematicObjectsControllerDescription description, IKinematicObjectsControllerStateModel state, IKinematicObjectsControllerStateChangeCooldownModel stateChangeCooldown, IReadOnlyList<KinematicObjectModel> kinematicObjects, IReadOnlyDictionary<Int32, DamageZoneModel> kinematicObjectIndexToDamageZone, PhysicsSceneModel physicsSceneModel) { }

	private static void WarpDamageZone(IReadOnlyDictionary<Int32, DamageZoneModel> kinematicObjectIndexToDamageZone, int kinematicObjectIndex, in Vector3 position, in Quaternion orientation, PhysicsSceneModel physicsSceneModel) { }

}

