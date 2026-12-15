namespace Utils.PhysicsSceneDebugRenderer;

public class PhysicsSceneDebugRenderer : IPhysicsSceneDebugRenderer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<PhysicsBodyId, Boolean> <>9__14_0; //Field offset: 0x8
		public static Func<PhysicsBodyId, Boolean> <>9__14_1; //Field offset: 0x10
		public static Func<PhysicsBodyId, Boolean> <>9__15_0; //Field offset: 0x18
		public static Func<PhysicsBodyId, Boolean> <>9__15_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool <OnDrawGizmosPhysicsSceneShapes>b__14_0(PhysicsBodyId _) { }

		internal bool <OnDrawGizmosPhysicsSceneShapes>b__14_1(PhysicsBodyId _) { }

		internal bool <OnDrawGizmosPhysicsSceneShapes>b__15_0(PhysicsBodyId _) { }

		internal bool <OnDrawGizmosPhysicsSceneShapes>b__15_1(PhysicsBodyId _) { }

	}

	private static readonly Color _bakedBodiesColor; //Field offset: 0x0
	private static readonly Color _staticColor; //Field offset: 0x10
	private static readonly Color _playerColor; //Field offset: 0x20
	private static readonly Color _dynamicColor; //Field offset: 0x30
	private static readonly Color _kinematicColor; //Field offset: 0x40
	private static readonly Color _disabledShotsColor; //Field offset: 0x50
	private static readonly Color _disabledGrenadeCollisionsColor; //Field offset: 0x60
	private static readonly Color _awakeBodiesColor; //Field offset: 0x70
	private static readonly Color _sleepBodiesColor; //Field offset: 0x80
	private readonly Dictionary<Byte, Color> _defaultSurfaceTypesColors; //Field offset: 0x10
	private readonly IBVHTree _bvhTree; //Field offset: 0x18
	private readonly IPhysicsRegularGrid _regularGrid; //Field offset: 0x20
	private readonly List<Int32> _queryResult; //Field offset: 0x28

	private static PhysicsSceneDebugRenderer() { }

	public PhysicsSceneDebugRenderer() { }

	public static void DrawBakedBody(PhysicsData data, PhysicsBodyId bodyId, bool drawOnlyAABB, bool drawDisabledShots, bool drawDisabledGrenadeCollisions, bool drawOnlySleepState, Func<PhysicsBodyId, Boolean> filter, PhysicsSceneDebugColorMode colorMode = 0) { }

	private static void DrawBakedBodyShape(PhysicsStaticShapesData data, StaticShapeType shapeType, int shapeId, Color color, int bodyType, PhysicsSceneDebugColorMode colorMode) { }

	public static void DrawRuntimeBody(PhysicsData data, in Vector3 pointOfViewPosition, float drawRadius, PhysicsBodyId bodyId, bool drawOnlyAABB, bool drawDisabledShots, bool drawDisabledGrenadeCollisions, bool drawOnlySleepState, Func<PhysicsBodyId, Boolean> filter, Dictionary<Byte, Color> terrainSurfaceTypesColors, PhysicsSceneDebugColorMode colorMode = 0) { }

	private static void DrawRuntimeBodyShape(PhysicsShapesData data, in Vector3 shapePosition, in Quaternion shapeOrientation, ShapeType shapeType, int shapeId, Color color, in Vector3 pointOfViewPosition, float drawRadius, Dictionary<Byte, Color> terrainSurfaceTypesColors, PhysicsSceneDebugColorMode colorMode = 0, int bodyType = 0) { }

	private static void DrawRuntimeBodyShapes(PhysicsData data, PhysicsBodyId bodyId, ref RigidBodyData body, in Color color, in Vector3 pointOfViewPosition, float drawRadius, Dictionary<Byte, Color> terrainSurfaceTypesColors, PhysicsSceneDebugColorMode colorMode = 0) { }

	public static Color GetDebugColor(PhysicsSceneDebugColorMode mode, int bodyType, int hitType, Color defaultColor) { }

	public override void OnDrawGizmosBVHTree(BVHTreeData treeData, int level, Color internalColor, Color leafColor) { }

	public override void OnDrawGizmosBVHTreeLeafs(BVHTreeData treeData, Color color) { }

	public override void OnDrawGizmosBVHTreeNode(BVHTreeData treeData, int nodeId, Color color) { }

	public void OnDrawGizmosPhysicsScene(PhysicsData data, in Vector3 pointOfViewPosition, float drawRadius, bool drawOnlyAABB, bool drawDisabledShots, bool drawDisabledGrenadeCollisions, bool drawOnlySleepState, Func<PhysicsBodyId, Boolean> runtimeBodiesFilter, Func<PhysicsBodyId, Boolean> bakedBodiesFilter, Dictionary<Byte, Color> terrainSurfaceTypesColors, PhysicsSceneDebugColorMode colorMode = 0) { }

	public void OnDrawGizmosPhysicsSceneShapes(PhysicsData data, in Vector3 pointOfViewPosition, float drawRadius) { }

	public override void OnDrawGizmosPhysicsSceneShapes(PhysicsData data) { }

	public override void OnDrawGizmosRegularGridItems(PhysicsRegularGridData regularGridData, Color color) { }

	private override void Utils.PhysicsSceneDebugRenderer.IPhysicsSceneDebugRenderer.OnDrawGizmosPhysicsScene(PhysicsData data, in Vector3 pointOfViewPosition, float drawRadius, bool drawOnlyAABB, bool drawDisabledShots, bool drawDisabledGrenadeCollisions, bool drawOnlySleepState, Func<PhysicsBodyId, Boolean> runtimeBodiesFilter, Func<PhysicsBodyId, Boolean> bakedBodiesFilter, Dictionary<Byte, Color> terrainSurfaceTypesColors, PhysicsSceneDebugColorMode colorMode) { }

	private override void Utils.PhysicsSceneDebugRenderer.IPhysicsSceneDebugRenderer.OnDrawGizmosPhysicsSceneShapes(PhysicsData data, in Vector3 pointOfViewPosition, float drawRadius) { }

}

