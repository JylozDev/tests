namespace Models.Models.SphereCast;

public class SphereCastModel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32, Boolean> <>9__12_0; //Field offset: 0x8
		public static Func<Int32, Boolean> <>9__12_1; //Field offset: 0x10
		public static Func<Int32, Boolean> <>9__13_0; //Field offset: 0x18
		public static Func<Int32, Boolean> <>9__14_0; //Field offset: 0x20
		public static Func<Int32, Boolean> <>9__15_0; //Field offset: 0x28
		public static Func<Int32, Boolean> <>9__20_0; //Field offset: 0x30
		public static Func<Int32, Boolean> <>9__21_0; //Field offset: 0x38
		public static Func<Int32, Boolean> <>9__21_1; //Field offset: 0x40
		public static Func<Int32, Boolean> <>9__22_0; //Field offset: 0x48

		private static <>c() { }

		public <>c() { }

		internal bool <BattleCharacterGroundSphereCast>b__12_0(int type) { }

		internal bool <BattleCharacterGroundSphereCast>b__12_1(int type) { }

		internal bool <CheckFreeSpaceForCrouch>b__14_0(int type) { }

		internal bool <CheckFreeSpaceForJump>b__13_0(int type) { }

		internal bool <CheckFreeSpaceForSafeZoneWarpPoint>b__20_0(int type) { }

		internal bool <LeanCameraToObstacle>b__15_0(int type) { }

		internal bool <MeleeAttackTargetSphereCast>b__21_0(int type) { }

		internal bool <MeleeAttackTargetSphereCast>b__21_1(int type) { }

		internal bool <PhysicsDebugSphereCast>b__22_0(int _) { }

	}

	private static readonly HashSet<PhysicsBodyId> _innerIgnoreBodies; //Field offset: 0x0
	private const int _battleCharacterGroundExcludeTypeFilter = 2304; //Field offset: 0x0
	private const int _battleCharacterGroundWithOnlyStaticIncludeTypeFilter = 2; //Field offset: 0x0
	private const int _freeSpaceForJumpExcludeTypeFilter = 2304; //Field offset: 0x0
	private const int _freeSpaceForCrouchExcludeTypeFilter = 2304; //Field offset: 0x0
	private const int _safeZoneWarpPointExcludeTypeFilter = 2304; //Field offset: 0x0
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x10
	private readonly IBroadPhaseCallback _broadPhaseCallback; //Field offset: 0x18
	private readonly SphereCastBroadPhaseResult _broadPhaseResult; //Field offset: 0x20
	private readonly SphereCastResult _narrowPhaseResult; //Field offset: 0x28
	private readonly HitBoxSphereCastBroadPhaseResult _hitBoxBroadPhaseResult; //Field offset: 0x30

	private static SphereCastModel() { }

	public SphereCastModel(PhysicsBodiesModel physicsBodiesModel, IBroadPhaseCallback broadPhaseCallback) { }

	public void BattleCharacterGroundSphereCast(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLengthDefault, float castRadiusDefault, float castLengthVsCharacter, float castRadiusVsCharacter, PhysicsBodyId characterBodyId, float groundSurfaceMinCos, bool onlyStaticCanBeGround, SphereCastResult result) { }

	private static AABB CalculateBoundsForCharacterPhysics(in Vector3 castFrom, in Vector3 castDirection, float castLengthDefault, float castRadiusDefault, float castLengthVsCharacter, float castRadiusVsCharacter) { }

	public bool CheckFreeSpaceForCrouch(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLengthDefault, float castRadiusDefault, float castLengthVsCharacter, float castRadiusVsCharacter, PhysicsBodyId characterBodyId) { }

	public bool CheckFreeSpaceForJump(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float staticCastLength, float dynamicCastLengthDefault, float castRadiusDefault, float dynamicCastLengthVsCharacter, float castRadiusVsCharacter, PhysicsBodyId characterBodyId) { }

	public bool CheckFreeSpaceForSafeZoneWarpPoint(PhysicsData data, in Vector3 castFrom, in Vector3 castTo, float castRadius, HashSet<PhysicsBodyId> ignoreBodyIds) { }

	private static HashSet<PhysicsBodyId> GetIgnoreBodiesSet(PhysicsBodyId ignoreBodyId) { }

	private static void HitBoxSphereCastNarrowPhaseDefault(HitBoxesData hitBoxesData, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, Func<Int32, Boolean> hitTypeFilter, HitBoxSphereCastBroadPhaseResult broadPhaseResult, HitBoxSphereCastResult result) { }

	private static void HitBoxSphereCastWithOverlapNarrowPhaseDefault(HitBoxesData hitBoxesData, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, Func<Int32, Boolean> hitTypeFilter, HitBoxSphereCastBroadPhaseResult broadPhaseResult, HitBoxSphereCastResult result) { }

	public bool IsHitBakedBody(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId bodyId) { }

	public bool IsHitBakedBody(PhysicsData data, in Vector3 castFrom, in Vector3 castTo, float castRadius, PhysicsBodyId bodyId) { }

	private static bool IsHitNarrowPhaseCharacterPhysics(PhysicsData data, PhysicsBodiesModel physicsBodiesModel, in Vector3 castFrom, in Vector3 castDirection, float castLengthDefault, float castRadiusDefault, float castLengthVsCharacter, float castRadiusVsCharacter, in AABB bounds, SphereCastBroadPhaseResult broadPhaseResult) { }

	private static bool IsHitNarrowPhaseDefault(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in AABB bounds, SphereCastBroadPhaseResult broadPhaseResult) { }

	public bool IsHitRuntimeBody(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId bodyId) { }

	public bool IsHitRuntimeBody(PhysicsData data, in Vector3 castFrom, in Vector3 castTo, float castRadius, PhysicsBodyId bodyId) { }

	public Vector3 LeanCameraToObstacle(PhysicsData data, in Vector3 castFrom, in Vector3 castTo, float castRadius, PhysicsBodyId ignoreBodyId) { }

	public void MeleeAttackTargetSphereCast(PhysicsData data, HitBoxesData hitBoxesData, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, PhysicsBodyId ignoreBodyId, HitBoxSphereCastResult hitBoxResult, SphereCastResult result) { }

	public bool PhysicsDebugSphereCast(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, out Vector3 contactPosition, out Vector3 contactNormal, out byte contactSurfaceType) { }

	private static void SphereCastNarrowPhaseCharacterPhysics(PhysicsData data, PhysicsBodiesModel physicsBodiesModel, in Vector3 castFrom, in Vector3 castDirection, float castLengthDefault, float castRadiusDefault, float castLengthVsCharacter, float castRadiusVsCharacter, in AABB bounds, bool calculateSurfaceType, SphereCastBroadPhaseResult broadPhaseResult, SphereCastResult result) { }

	private static void SphereCastNarrowPhaseDefault(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in AABB bounds, bool calculateSurfaceType, SphereCastBroadPhaseResult broadPhaseResult, SphereCastResult result) { }

	private static void SphereCastWithOverlapNarrowPhaseDefault(PhysicsData data, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in AABB bounds, bool calculateSurfaceType, SphereCastBroadPhaseResult broadPhaseResult, SphereCastResult result) { }

}

