namespace Models.Models.Raycast;

public class RaycastModel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32, Boolean> <>9__8_0; //Field offset: 0x8
		public static Func<Int32, Boolean> <>9__8_1; //Field offset: 0x10
		public static Func<Int32, Boolean> <>9__9_0; //Field offset: 0x18
		public static Func<Int32, Boolean> <>9__9_1; //Field offset: 0x20
		public static Func<Int32, Boolean> <>9__10_0; //Field offset: 0x28
		public static Func<Int32, Boolean> <>9__10_1; //Field offset: 0x30
		public static Func<Int32, Boolean> <>9__11_0; //Field offset: 0x38
		public static Func<Int32, Boolean> <>9__11_1; //Field offset: 0x40
		public static Func<Int32, Boolean> <>9__12_0; //Field offset: 0x48
		public static Func<Int32, Boolean> <>9__12_1; //Field offset: 0x50
		public static Func<BreakableColliderDescription, Boolean> <>9__12_2; //Field offset: 0x58
		public static Func<Int32, Boolean> <>9__13_0; //Field offset: 0x60
		public static Func<Int32, Boolean> <>9__13_1; //Field offset: 0x68
		public static Func<BreakableColliderDescription, Boolean> <>9__13_2; //Field offset: 0x70
		public static Func<Int32, Boolean> <>9__15_0; //Field offset: 0x78
		public static Func<Int32, Boolean> <>9__15_1; //Field offset: 0x80
		public static Func<Int32, Boolean> <>9__18_0; //Field offset: 0x88
		public static Func<Int32, Boolean> <>9__18_1; //Field offset: 0x90
		public static Func<BreakableColliderDescription, Boolean> <>9__18_2; //Field offset: 0x98
		public static Func<Int32, Boolean> <>9__19_0; //Field offset: 0xA0
		public static Func<Int32, Boolean> <>9__19_1; //Field offset: 0xA8
		public static Func<Int32, Boolean> <>9__20_0; //Field offset: 0xB0
		public static Func<Int32, Boolean> <>9__20_1; //Field offset: 0xB8
		public static Func<Int32, Boolean> <>9__21_0; //Field offset: 0xC0

		private static <>c() { }

		public <>c() { }

		internal bool <BattleAssistanceRaycast>b__9_0(int type) { }

		internal bool <BattleAssistanceRaycast>b__9_1(int type) { }

		internal bool <GrenadeHitTargetRaycast>b__18_0(int type) { }

		internal bool <GrenadeHitTargetRaycast>b__18_1(int type) { }

		internal bool <GrenadeHitTargetRaycast>b__18_2(BreakableColliderDescription breakableCollider) { }

		internal bool <GrenadeThroughTransparentViewCollidersRaycast>b__19_0(int type) { }

		internal bool <GrenadeThroughTransparentViewCollidersRaycast>b__19_1(int type) { }

		internal bool <HelicopterVfxRaycast>b__20_0(int type) { }

		internal bool <HelicopterVfxRaycast>b__20_1(int _) { }

		internal bool <InteractRaycast>b__15_0(int type) { }

		internal bool <InteractRaycast>b__15_1(int type) { }

		internal bool <PredictShotRaycast>b__12_0(int type) { }

		internal bool <PredictShotRaycast>b__12_1(int type) { }

		internal bool <PredictShotRaycast>b__12_2(BreakableColliderDescription breakableCollider) { }

		internal bool <SafeZoneWarpPositionRaycast>b__13_0(int type) { }

		internal bool <SafeZoneWarpPositionRaycast>b__13_1(int _) { }

		internal bool <SafeZoneWarpPositionRaycast>b__13_2(BreakableColliderDescription _) { }

		internal bool <ShotDirectionRaycast>b__10_0(int type) { }

		internal bool <ShotDirectionRaycast>b__10_1(int type) { }

		internal bool <ShotRaycast>b__11_0(int type) { }

		internal bool <ShotRaycast>b__11_1(int _) { }

		internal bool <SimpleDotPhysicsRaycast>b__21_0(int _) { }

		internal bool <TargetRaycast>b__8_0(int type) { }

		internal bool <TargetRaycast>b__8_1(int type) { }

	}

	private static readonly HashSet<PhysicsBodyId> _innerIgnoreRigidBodies; //Field offset: 0x0
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x10
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x18
	private readonly bool _hitBoxesEnabled; //Field offset: 0x20
	private readonly RaycastResult _physicsResult; //Field offset: 0x28
	private readonly RaycastResult _hitBoxResult; //Field offset: 0x30
	private readonly RaycastResult _innerResult; //Field offset: 0x38

	private static RaycastModel() { }

	public RaycastModel(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, bool hitBoxesEnabled) { }

	public bool BattleAssistanceRaycast(PhysicsData physicsData, HitBoxesData hitBoxesData, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength) { }

	private static HashSet<PhysicsBodyId> GetIgnoreBodiesSet(PhysicsBodyId ignoreBodyId) { }

	public bool GrenadeHitTargetRaycast(PhysicsData physicsData, HitBoxesData hitBoxesData, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, HashSet<PhysicsBodyId> ignoreBodies) { }

	public bool GrenadeThroughTransparentViewCollidersRaycast(PhysicsData physicsData, HitBoxesData hitBoxesData, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, HashSet<PhysicsBodyId> ignoreBodies) { }

	public bool HelicopterVfxRaycast(PhysicsData physicsData, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, PhysicsBodyId ignoreBodyId, out Vector3 position, out byte surfaceType) { }

	public bool InteractRaycast(PhysicsData physicsData, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, HashSet<PhysicsBodyId> ignoreBodies) { }

	public bool InteractRaycast(PhysicsData physicsData, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, HashSet<PhysicsBodyId> ignoreBodies, out Vector3 contactPosition, out PhysicsBodyId contactBodyId) { }

	private bool InteractRaycast(PhysicsData physicsData, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, HashSet<PhysicsBodyId> ignoreBodies, RaycastResult result) { }

	public void PredictShotRaycast(PhysicsData physicsData, HitBoxesData hitBoxesData, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, float shotStartOffsetFromCamera, PhysicsBodyId ignoreBodyId, RaycastResult result) { }

	private void RaycastQuery(PhysicsData physicsData, HitBoxesData hitBoxesData, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, HashSet<PhysicsBodyId> ignoreBodies, Func<Int32, Boolean> bodyTypeFilter, Func<Int32, Boolean> hitTypeFilter, bool calculateSurfaceType, RaycastResult result) { }

	public bool SafeZoneWarpPositionOnObstacleRaycast(PhysicsData physicsData, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, HashSet<PhysicsBodyId> obstacleBodyIds, out Vector3 position) { }

	public Vector3 SafeZoneWarpPositionRaycast(PhysicsData physicsData, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength) { }

	public void ShotDirectionRaycast(PhysicsData physicsData, HitBoxesData hitBoxesData, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, float shotStartOffsetFromCamera, PhysicsBodyId ignoreBodyId, RaycastResult result) { }

	public void ShotRaycast(PhysicsData physicsData, HitBoxesData hitBoxesData, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, float shotStartOffsetFromCamera, PhysicsBodyId ignoreBodyId, RaycastResult result) { }

	public void SimpleDotPhysicsRaycast(PhysicsData physicsData, HitBoxesData hitBoxesData, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, PhysicsBodyId ignoreBodyId, bool calculateSurfaceType, Func<Int32, Boolean> bodyTypeFilter, RaycastResult result) { }

	public bool TargetRaycast(PhysicsData physicsData, HitBoxesData hitBoxesData, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, float shotStartOffsetFromCamera, PhysicsBodyId ignoreBodyId, out Vector3 contactPosition, out float contactSqrDistance, out PhysicsBodyId contactBodyId) { }

}

