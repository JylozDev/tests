namespace Models.Physics.PhysicsRaycaster;

public interface IPhysicsRaycaster
{

	public void Raycast(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	public void RaycastBakedStatic(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	public void RaycastBody(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, PhysicsBodyId bodyId, bool calculateSurfaceType, RaycastResult result) { }

	public void RaycastDynamic(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	public void RaycastRuntimeDynamic(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	public void RaycastRuntimeStatic(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	public void RaycastStatic(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

}

