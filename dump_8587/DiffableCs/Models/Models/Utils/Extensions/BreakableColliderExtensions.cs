namespace Models.Utils.Extensions;

public static class BreakableColliderExtensions
{
	public const float HighVelocityContactBottomLimit = 15; //Field offset: 0x0

	private static void CalculateHitArgs(PhysicsSceneModel physicsSceneModel, PhysicsBodyId bodyId, in Vector3 hitSourcePosition, in Vector3 hitPosition, out Vector3 hitLocalPosition, out Vector3 hitLocalDirection) { }

	public static bool CanBreakByShotType(BreakableColliderDescription breakableColliderDescription, ShotEventType shotEventType) { }

	public static BreakableColliderHitTypeDescription GetHitTypeByShotEventType(ShotEventType shotEventType) { }

	public static bool IsBreakableCollider(PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId bodyId) { }

	public static bool IsBrokenCollider(PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId bodyId) { }

	public static bool IsNotBrokenBreakableCollider(PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId bodyId) { }

	public static void RestoreAllBreakableCollidersInDoor(DoorModel doorModel) { }

	public static void RestoreAllBreakableCollidersInSet(BreakableColliderSetModel breakableColliderSetModel) { }

	public static void RestoreBreakableCollider(BreakableColliderSetModel breakableColliderSetModel, int breakableColliderIndex) { }

	public static void RestoreDoorBreakableCollider(DoorModel doorModel, int breakableColliderIndex) { }

	public static bool TryGetBreakableColliderDescription(PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId bodyId, out BreakableColliderDescription breakableCollider) { }

	public static bool TryGetDoorBreakableColliderDescription(DoorModel doorModel, PhysicsBodyId bodyId, out BreakableColliderDescription breakableCollider) { }

	public static bool TryGetSetBreakableColliderDescription(BreakableColliderSetModel breakableColliderSetModel, PhysicsBodyId bodyId, out BreakableColliderDescription breakableCollider) { }

	public static bool TryHitBreakableCollider(PhysicsSceneModel physicsSceneModel, BreakableColliderSetModel breakableColliderSetModel, int breakInitiatorEntityId, PhysicsBodyId bodyId, in Vector3 hitSourcePosition, in Vector3 hitPosition, BreakableColliderHitTypeDescription hitType) { }

	public static bool TryHitDoorBreakableCollider(PhysicsSceneModel physicsSceneModel, DoorModel doorModel, int breakInitiatorEntityId, PhysicsBodyId bodyId, in Vector3 hitSourcePosition, in Vector3 hitPosition, BreakableColliderHitTypeDescription hitType) { }

}

