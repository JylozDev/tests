namespace Models.HitBox.SphereCast;

public static class HitBoxSphereCastBroadPhase
{

	private static void AddHitBoxToResult(HitBoxSphereCastBroadPhaseResult result, int hitBoxId, PhysicsBodyId bodyId) { }

	public static void ClearResult(HitBoxSphereCastBroadPhaseResult result) { }

	public static void Query(HitBoxesData data, in AABB bounds, HashSet<PhysicsBodyId> ignoreBodies, HitBoxSphereCastBroadPhaseResult result) { }

}

