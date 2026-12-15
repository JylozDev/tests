namespace Models.Physics.PhysicsRaycaster;

public class PhysicsRaycaster : IPhysicsRaycaster
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32, Boolean> <>9__11_0; //Field offset: 0x8
		public static Func<Int32, Boolean> <>9__11_1; //Field offset: 0x10
		public static Func<Int32, Boolean> <>9__11_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <RaycastBody>b__11_0(int _) { }

		internal bool <RaycastBody>b__11_1(int _) { }

		internal bool <RaycastBody>b__11_2(int _) { }

	}

	private readonly IBVHTree _tree; //Field offset: 0x10
	private readonly IPhysicsRegularGrid _regularGrid; //Field offset: 0x18
	private readonly List<Int32> _queryResult; //Field offset: 0x20
	private readonly List<PhysicsBodyId> _broadPhaseBodiesResult; //Field offset: 0x28

	public PhysicsRaycaster(IBVHTree tree, IPhysicsRegularGrid regularGrid) { }

	private override void Models.Physics.PhysicsRaycaster.IPhysicsRaycaster.Raycast(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	private override void Models.Physics.PhysicsRaycaster.IPhysicsRaycaster.RaycastBakedStatic(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	private override void Models.Physics.PhysicsRaycaster.IPhysicsRaycaster.RaycastBody(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, PhysicsBodyId bodyId, bool calculateSurfaceType, RaycastResult result) { }

	private override void Models.Physics.PhysicsRaycaster.IPhysicsRaycaster.RaycastDynamic(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	private override void Models.Physics.PhysicsRaycaster.IPhysicsRaycaster.RaycastRuntimeDynamic(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	private override void Models.Physics.PhysicsRaycaster.IPhysicsRaycaster.RaycastRuntimeStatic(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	private override void Models.Physics.PhysicsRaycaster.IPhysicsRaycaster.RaycastStatic(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	public void Raycast(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	public void RaycastBakedStatic(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	private void RaycastBodiesNarrowPhase(PhysicsShapesData shapesData, RigidBodyData[] bodiesNodes, PhysicsBodyIdType bodyIdType, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> hitTypeFilter, bool calculateSurfaceType, RaycastResult result) { }

	public void RaycastBody(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, PhysicsBodyId bodyId, bool calculateSurfaceType, RaycastResult result) { }

	private void RaycastCompoundShapeNarrowPhase(PhysicsShapesData shapesData, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, ref RigidBodyData body, PhysicsBodyId bodyId, Func<Int32, Boolean> hitTypeFilter, bool calculateSurfaceType, RaycastResult result) { }

	public void RaycastDynamic(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	[Conditional("DEVELOP")]
	private static void RaycastParamsValidation(in Vector3 rayFrom, in Vector3 rayDirection, float rayLength) { }

	private void RaycastRegularGrid(PhysicsRegularGridData regularGridData, PhysicsShapesData shapesData, RigidBodyData[] bodiesNodes, PhysicsBodyIdType bodyIdType, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	private void RaycastRegularGridBroadPhase(PhysicsRegularGridData regularGridData, RigidBodyData[] bodiesNodes, PhysicsBodyIdType bodyIdType, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, HashSet<PhysicsBodyId> ignoreBodies) { }

	public void RaycastRuntimeDynamic(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	public void RaycastRuntimeStatic(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	private void RaycastSingleShapeNarrowPhase(PhysicsShapesData shapesData, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, ref RigidBodyData body, PhysicsBodyId bodyId, Func<Int32, Boolean> hitTypeFilter, bool calculateSurfaceType, RaycastResult result) { }

	public void RaycastStatic(PhysicsData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	private void RaycastStaticBodiesNarrowPhase(PhysicsStaticShapesData shapesData, StaticBodyData[] bodiesNodes, PhysicsBodyIdType bodyIdType, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> hitTypeFilter, bool calculateSurfaceType, RaycastResult result) { }

	private void RaycastStaticTree(BVHTreeData treeData, PhysicsStaticShapesData shapesData, StaticBodyData[] bodiesNodes, PhysicsBodyIdType bodyIdType, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	private void RaycastStaticTreeBroadPhase(BVHTreeData treeData, StaticBodyData[] bodiesNodes, PhysicsBodyIdType bodyIdType, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, HashSet<PhysicsBodyId> ignoreBodies) { }

	private void RaycastTree(BVHTreeData treeData, PhysicsShapesData shapesData, RigidBodyData[] bodiesNodes, PhysicsBodyIdType bodyIdType, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, bool calculateSurfaceType, RaycastResult result) { }

	private void RaycastTreeBroadPhase(BVHTreeData treeData, RigidBodyData[] bodiesNodes, PhysicsBodyIdType bodyIdType, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<Int32, Boolean> bodyTypeFilter, HashSet<PhysicsBodyId> ignoreBodies) { }

}

