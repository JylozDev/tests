namespace Models.Physics.PhysicsOverlaps;

public interface IPhysicsOverlaps
{

	public void Overlaps(PhysicsData data, in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void Overlaps(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsBakedStatic(PhysicsData data, in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsBakedStatic(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsRuntime(PhysicsData data, in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsRuntime(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsRuntimeDynamic(PhysicsData data, in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsRuntimeDynamic(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsRuntimeStatic(PhysicsData data, in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsRuntimeStatic(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsStatic(PhysicsData data, in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsStatic(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

}

