namespace Models.Physics.PhysicsOverlaps;

public class PhysicsOverlaps : IPhysicsOverlaps
{
	private readonly IBVHTree _bvhTree; //Field offset: 0x10
	private readonly IPhysicsRegularGrid _regularGrid; //Field offset: 0x18
	private readonly List<Int32> _queryResult; //Field offset: 0x20

	public PhysicsOverlaps(IBVHTree bvhTree, IPhysicsRegularGrid regularGrid) { }

	private override void Models.Physics.PhysicsOverlaps.IPhysicsOverlaps.Overlaps(PhysicsData data, in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	private override void Models.Physics.PhysicsOverlaps.IPhysicsOverlaps.OverlapsBakedStatic(PhysicsData data, in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	private override void Models.Physics.PhysicsOverlaps.IPhysicsOverlaps.OverlapsRuntime(PhysicsData data, in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	private override void Models.Physics.PhysicsOverlaps.IPhysicsOverlaps.OverlapsRuntimeDynamic(PhysicsData data, in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	private override void Models.Physics.PhysicsOverlaps.IPhysicsOverlaps.OverlapsRuntimeStatic(PhysicsData data, in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	private override void Models.Physics.PhysicsOverlaps.IPhysicsOverlaps.OverlapsStatic(PhysicsData data, in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public override void Overlaps(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void Overlaps(PhysicsData data, in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	private void OverlapsAABBRegularGrid(PhysicsRegularGridData regularGridData, PhysicsLinkedListData<RigidBodyData> bodiesData, PhysicsBodyIdType bodyIdType, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	private void OverlapsAABBStaticTree(BVHTreeData treeData, PhysicsLinkedListData<StaticBodyData> bodiesData, PhysicsBodyIdType bodyIdType, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	private void OverlapsAABBTree(BVHTreeData tree, PhysicsLinkedListData<RigidBodyData> bodiesData, PhysicsBodyIdType bodyIdType, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public override void OverlapsBakedStatic(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsBakedStatic(PhysicsData data, in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsRuntime(PhysicsData data, in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public override void OverlapsRuntime(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsRuntimeDynamic(PhysicsData data, in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public override void OverlapsRuntimeDynamic(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsRuntimeStatic(PhysicsData data, in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public override void OverlapsRuntimeStatic(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public void OverlapsStatic(PhysicsData data, in AABB aabb, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

	public override void OverlapsStatic(PhysicsData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, Func<Int32, Boolean> bodyTypeFilter, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> result) { }

}

