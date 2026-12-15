namespace Utils.PhysicsSceneDebugRenderer;

public interface IPhysicsSceneDebugRenderer
{

	public void OnDrawGizmosBVHTree(BVHTreeData treeData, int level, Color internalColor, Color leafColor) { }

	public void OnDrawGizmosBVHTreeLeafs(BVHTreeData treeData, Color color) { }

	public void OnDrawGizmosBVHTreeNode(BVHTreeData treeData, int nodeId, Color color) { }

	public void OnDrawGizmosPhysicsScene(PhysicsData data, in Vector3 pointOfViewPosition, float drawRadius, bool drawOnlyAABB, bool drawDisabledShots, bool drawDisabledGrenadeCollisions, bool drawOnlySleepState, Func<PhysicsBodyId, Boolean> runtimeBodiesFilter, Func<PhysicsBodyId, Boolean> bakedBodiesFilter, Dictionary<Byte, Color> terrainSurfaceTypesColors, PhysicsSceneDebugColorMode colorMode = 0) { }

	public void OnDrawGizmosPhysicsSceneShapes(PhysicsData data) { }

	public void OnDrawGizmosPhysicsSceneShapes(PhysicsData data, in Vector3 pointOfViewPosition, float drawRadius) { }

	public void OnDrawGizmosRegularGridItems(PhysicsRegularGridData regularGridData, Color color) { }

}

