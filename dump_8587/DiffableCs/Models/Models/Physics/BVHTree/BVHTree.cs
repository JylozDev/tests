namespace Models.Physics.BVHTree;

public class BVHTree : IBVHTree
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32, Boolean> <>9__19_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <CalculateNodesCount>b__19_0(int _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		public BVHTree <>4__this; //Field offset: 0x10
		public BVHTreeData tree; //Field offset: 0x18

		public <>c__DisplayClass20_0() { }

		internal bool <CalculateLeafsCount>b__0(int nodeId) { }

	}

	private const int NullNode = -1; //Field offset: 0x0
	private const float AABBExtention = 0,1; //Field offset: 0x0
	private const float AABBMovementMultiplier = 4; //Field offset: 0x0
	private readonly PriorityQueueData<ValueTuple`2<Int32, Single>> _queue; //Field offset: 0x10
	private Int32[] _queryQueue; //Field offset: 0x18
	private int _queryQueueSize; //Field offset: 0x20

	public BVHTree() { }

	private int AllocateNode(BVHTreeData tree) { }

	public override BVHTreeData BuildTree(int capacity) { }

	private BVHTreeData BuildTree() { }

	private int BuildTreeWithTopDownAlgorithm(List<BVHTreeBuildInputItem> input, List<BVHTreeBuildOutputItem> output, int startIndex, int count, int iterations, float limitLeftX, float limitRightX, float limitLeftY, float limitRightY, float limitLeftZ, float limitRightZ) { }

	public override List<BVHTreeBuildOutputItem> BuildTreeWithTopDownAlgorithm(List<BVHTreeBuildInputItem> input, int iterations, float limitLeftX, float limitRightX, float limitLeftY, float limitRightY, float limitLeftZ, float limitRightZ) { }

	private int CalculateLeafsCount(BVHTreeData tree, Func<Int32, Boolean> filter) { }

	public override int CalculateLeafsCount(BVHTreeData tree) { }

	private int CalculateLeafsCountIteration(BVHTreeNode[] treeNodes, Func<Int32, Boolean> filter, int nodeId) { }

	public override int CalculateNodesCount(BVHTreeData tree) { }

	public override void ClearTree(BVHTreeData tree) { }

	private bool ContainsAABB(BVHTreeData tree, int id1, float minX2, float minY2, float minZ2, float maxX2, float maxY2, float maxZ2) { }

	private bool ContainsAABB(float minX1, float minY1, float minZ1, float maxX1, float maxY1, float maxZ1, float minX2, float minY2, float minZ2, float maxX2, float maxY2, float maxZ2) { }

	private void ExpandNodes(BVHTreeData tree, int capacity) { }

	private int FindBestSibling(BVHTreeData tree, int id) { }

	private void FreeNode(BVHTreeData tree, int id) { }

	private bool GetOverlaps(BVHTreeData tree1, int id1, BVHTreeData tree2, int id2) { }

	private float GetSurfaceArea(BVHTreeData tree, int id) { }

	private void GetUnion(BVHTreeData tree, int id1, int id2, int resultId) { }

	private void GetUnion(BVHTreeData tree, int id1, int id2, out float resultMinX, out float resultMinY, out float resultMinZ, out float resultMaxX, out float resultMaxY, out float resultMaxZ) { }

	private float GetUnionSurfaceArea(BVHTreeData tree, int id1, int id2) { }

	public override int Insert(BVHTreeData tree, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, int userData = 0) { }

	private void InsertNode(BVHTreeData tree, int id) { }

	private bool IsLeaf(BVHTreeData tree, int id) { }

	public override bool IsOverlaps(BVHTreeData tree1, int treeId1, BVHTreeData tree2, int treeId2) { }

	private override bool Models.Physics.BVHTree.IBVHTree.RaycastCheck(BVHTreeData tree, int treeId, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength) { }

	public override bool Move(BVHTreeData tree, int id, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, float movementX, float movementY, float movementZ) { }

	private bool OverlapsAABB(float minX1, float minY1, float minZ1, float maxX1, float maxY1, float maxZ1, float minX2, float minY2, float minZ2, float maxX2, float maxY2, float maxZ2) { }

	public override void OverlapsQuery(BVHTreeData tree, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, List<Int32> result) { }

	private bool RaycastAABB(ref BVHTreeNode node, float rayFromX, float rayFromY, float rayFromZ, float rayDirectionX, float rayDirectionY, float rayDirectionZ, float rayLength) { }

	public bool RaycastCheck(BVHTreeData tree, int treeId, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength) { }

	public override void RaycastQuery(BVHTreeData tree, float rayFromX, float rayFromY, float rayFromZ, float rayDirectionX, float rayDirectionY, float rayDirectionZ, float rayLength, List<Int32> result) { }

	private void RefittingBranch(BVHTreeData tree, int id) { }

	public override void Remove(BVHTreeData tree, int id) { }

	private void RemoveNode(BVHTreeData tree, int id) { }

	private void Rotate(BVHTreeData tree, int id) { }

	private void SeparateItemsByPlane(List<BVHTreeBuildInputItem> input, int startIndex, int count, in Vector3 planeNormal, float planePosition, out int leftCount, out int rightCount) { }

	private void SetAABB(BVHTreeData tree, int id, float minX, float minY, float minZ, float maxX, float maxY, float maxZ) { }

	public override void SetInternalNodeUnsafe(BVHTreeData tree, int id, int parent, int child1, int child2) { }

	public override void SetLeafNodeUnsafe(BVHTreeData tree, int id, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, int parent, int userData) { }

	private float SurfaceAreaAABB(float minX, float minY, float minZ, float maxX, float maxY, float maxZ) { }

	private bool TryCalculateUnionForAABBList(List<BVHTreeBuildInputItem> input, int startIndex, int count, out AABB unionAABB) { }

	private bool TryFindBestSeparationAlongAxis(List<BVHTreeBuildInputItem> input, int startIndex, int count, in Vector3 axis, float leftAxisLimit, float rightAxisLimit, int iterations, out float bestPlanePosition, out float bestSeparationCostValue) { }

	private void UnionAABB(ref BVHTreeNode node1, ref BVHTreeNode node2, out float resultMinX, out float resultMinY, out float resultMinZ, out float resultMaxX, out float resultMaxY, out float resultMaxZ) { }

	public override void UpdateCapacityByMinNodesCount(BVHTreeData tree, int minNodesCount) { }

	public override void Warp(BVHTreeData tree, int id, float minX, float minY, float minZ, float maxX, float maxY, float maxZ) { }

}

