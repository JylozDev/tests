namespace Models.Physics.SphereCast;

public static class SphereCastBroadPhase
{
	private static readonly IBVHTree _bvhTree; //Field offset: 0x0
	private static readonly IPhysicsRegularGrid _regularGrid; //Field offset: 0x8
	private static readonly List<Int32> _overlapsQueryResult; //Field offset: 0x10

	private static SphereCastBroadPhase() { }

	private static void AddBodyToResult(SphereCastBroadPhaseResult result, PhysicsBodyId bodyId) { }

	public static void BakedStaticTreeQuery(PhysicsData data, in AABB bounds, Func<Int32, Boolean> bodyTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, SphereCastBroadPhaseResult result) { }

	public static void ClearResult(SphereCastBroadPhaseResult result) { }

	public static void RuntimeDynamicRegularGridQuery(PhysicsData data, in AABB bounds, Func<Int32, Boolean> bodyTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, SphereCastBroadPhaseResult result) { }

	public static void RuntimeStaticTreeQuery(PhysicsData data, in AABB bounds, Func<Int32, Boolean> bodyTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, SphereCastBroadPhaseResult result) { }

}

