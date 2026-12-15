namespace Models.Physics.Utils;

public static class RaycastUtils
{

	public static bool GetClosestContactFromResult(RaycastResult result, out Vector3 position, out Vector3 normal, out PhysicsBodyId bodyId, out float sqrDistance, out int hitType, out byte surfaceType) { }

	public static void RemoveAccessEntitiesDisabledColliders(RaycastResult result, PhysicsBodiesModel physicsBodiesModel) { }

	public static void RemoveBreakableColliders(RaycastResult result, PhysicsBodiesModel physicsBodiesModel, Func<BreakableColliderDescription, Boolean> filter) { }

	public static void RemoveBrokenColliders(RaycastResult result, PhysicsBodiesModel physicsBodiesModel) { }

	public static void RemoveCameraColliders(RaycastResult result, PhysicsBodiesModel physicsBodiesModel) { }

	public static void RemoveCollidersWithHitBoxes(RaycastResult result, PhysicsBodiesModel physicsBodiesModel) { }

	public static void RemoveCollidersWithHitBoxesAndWithoutHitBoxesAccess(RaycastResult result, PhysicsBodiesModel physicsBodiesModel) { }

	public static void RemoveLootObjects(RaycastResult result, PhysicsBodiesModel physicsBodiesModel) { }

	public static void RemoveTakenLootObjects(RaycastResult result, PhysicsBodiesModel physicsBodiesModel) { }

	public static void RemoveTransparentViewColliders(RaycastResult result, PhysicsBodiesModel physicsBodiesModel) { }

	public static void RemoveVigilantNpcColliders(RaycastResult result, PhysicsBodiesModel physicsBodiesModel) { }

	public static void RemoveVulnerableEntitiesBetweenCharacterAndCamera(RaycastResult result, PhysicsBodiesModel physicsBodiesModel, float shotStartOffsetFromCamera) { }

	public static void SortResultByDistance(RaycastResult result) { }

}

