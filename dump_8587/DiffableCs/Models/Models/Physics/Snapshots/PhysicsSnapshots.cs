namespace Models.Physics.Snapshots;

public static class PhysicsSnapshots
{

	public static PhysicsData BuildQueriesSnapshotStorageForPhysicsData(int capacity = 32) { }

	public static BVHTreeData BuildSnapshotStorageForBVHTreeData(int capacity) { }

	public static PhysicsLinkedListData<T> BuildSnapshotStorageForPhysicsLinkedListData(int capacity) { }

	public static PhysicsLinkedListLinksData BuildSnapshotStorageForPhysicsLinkedListLinksData(int capacity) { }

	public static PhysicsRegularGridData BuildSnapshotStorageForPhysicsRegularGridData(int nodesCapacity, int itemsCapacity, int linksCapacity) { }

	public static PhysicsShapeLinkedListData<T> BuildSnapshotStorageForPhysicsShapeLinkedListData(int capacity) { }

	public static PhysicsShapesData BuildSnapshotStorageForPhysicsShapesData(int playerShapesCapacity, int sphereShapesCapacity, int boxShapesCapacity, int roundedBoxShapesCapacity, int triangleShapesCapacity, int capsuleShapesCapacity, int hullShapesCapacity, int terrainShapesCapacity, int compoundShapesCapacity, int hullDataCapacity, int localTransformsCapacity, int compoundItemsCapacity) { }

	public static void MakeQueriesSnapshotForPhysicsData(PhysicsData source, PhysicsData destination) { }

	public static void MakeSnapshotForBVHTreeData(BVHTreeData source, BVHTreeData destination) { }

	public static void MakeSnapshotForPhysicsLinkedListData(PhysicsLinkedListData<T> source, PhysicsLinkedListData<T> destination) { }

	public static void MakeSnapshotForPhysicsLinkedListData(PhysicsLinkedListData<T> source, PhysicsLinkedListData<T> destination, Copy<T> handler) { }

	public static void MakeSnapshotForPhysicsLinkedListLinksData(PhysicsLinkedListLinksData source, PhysicsLinkedListLinksData destination) { }

	public static void MakeSnapshotForPhysicsRegularGridData(PhysicsRegularGridData source, PhysicsRegularGridData destination) { }

	public static void MakeSnapshotForPhysicsShapeLinkedListData(PhysicsShapeLinkedListData<T> source, PhysicsShapeLinkedListData<T> destination) { }

	public static void MakeSnapshotForPhysicsShapesData(PhysicsShapesData source, PhysicsShapesData destination) { }

}

