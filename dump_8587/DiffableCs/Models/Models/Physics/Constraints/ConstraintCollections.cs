namespace Models.Physics.Constraints;

public static class ConstraintCollections
{

	public static int AddDistanceNormalConstraint(PhysicsData data, PhysicsBodyId bodyId, in Vector3 positionOffset, in Vector3 planePoint, in Vector3 planeNormal, float distance, float errorCorrection) { }

	public static int AddLinearVelocityLimitationConstraint(PhysicsData data, PhysicsBodyId bodyId, in Vector3 normal) { }

	public static int AddStaticContactConstraint(PhysicsData data, PhysicsBodyId bodyId, in Vector3 worldOffsetA, in Vector3 worldNormalOnB, float error, float errorCorrection, float restitution) { }

	public static void RemoveAllConstraintsForBody(PhysicsData data, PhysicsBodyId bodyId) { }

	public static void RemoveDistanceNormalConstraint(PhysicsData data, int id) { }

	public static void RemoveLinearVelocityLimitationConstraint(PhysicsData data, int id) { }

	public static void RemoveStaticContactConstraint(PhysicsData data, int id) { }

}

