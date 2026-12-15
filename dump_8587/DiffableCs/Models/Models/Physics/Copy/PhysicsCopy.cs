namespace Models.Physics.Copy;

public static class PhysicsCopy
{

	public static void CopyArray(ref T[] source, ref T[] destination) { }

	public static void CopyArray(ref T[] source, ref T[] destination, Copy<T> handler) { }

	public static BVHTreeData CopyBVHTreeData(BVHTreeData source) { }

	public static PhysicsConstraintsData CopyPhysicsConstraintsData(PhysicsConstraintsData source) { }

	public static PhysicsData CopyPhysicsData(PhysicsData source) { }

	public static PhysicsLinkedListData<T> CopyPhysicsLinkedListData(PhysicsLinkedListData<T> source) { }

	public static PhysicsLinkedListData<T> CopyPhysicsLinkedListData(PhysicsLinkedListData<T> source, Copy<T> handler) { }

	public static PhysicsLinkedListLinksData CopyPhysicsLinkedListData(PhysicsLinkedListLinksData source) { }

	public static PhysicsListData<T> CopyPhysicsListData(PhysicsListData<T> source) { }

	public static PhysicsQueueData<T> CopyPhysicsQueueData(PhysicsQueueData<T> source) { }

	public static PhysicsRegularGridData CopyPhysicsRegularGridData(PhysicsRegularGridData source) { }

	public static PhysicsShapeLinkedListData<T> CopyPhysicsShapeLinkedListData(PhysicsShapeLinkedListData<T> source) { }

	public static PhysicsShapesData CopyPhysicsShapesData(PhysicsShapesData source) { }

	public static void CopyTerrainShapeData(ref TerrainShapeData source, ref TerrainShapeData destination) { }

}

