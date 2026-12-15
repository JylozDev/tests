namespace Models.Utils.Extensions;

public static class GrenadeExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32, Boolean> <>9__4_0; //Field offset: 0x8
		public static Func<Int32, Boolean> <>9__4_1; //Field offset: 0x10
		public static Func<Int32, Boolean> <>9__5_0; //Field offset: 0x18
		public static Func<Int32, Boolean> <>9__5_1; //Field offset: 0x20
		public static Func<Int32, Boolean> <>9__6_0; //Field offset: 0x28
		public static Func<Int32, Boolean> <>9__6_1; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal bool <SearchBattleCharactersForInstantBlindEffectBroadPhase>b__5_0(int _) { }

		internal bool <SearchBattleCharactersForInstantBlindEffectBroadPhase>b__5_1(int _) { }

		internal bool <SearchEntitiesForInstantDamageBroadPhase>b__4_0(int _) { }

		internal bool <SearchEntitiesForInstantDamageBroadPhase>b__4_1(int _) { }

		internal bool <SearchEntitiesForPeriodDamageBroadPhase>b__6_0(int _) { }

		internal bool <SearchEntitiesForPeriodDamageBroadPhase>b__6_1(int _) { }

	}

	private static readonly List<PhysicsBodyId> _queryResult; //Field offset: 0x0
	private static readonly HashSet<PhysicsBodyId> _debugBattleCharactersBodies; //Field offset: 0x8
	private static readonly HashSet<PhysicsBodyId> _debugNonBattleCharactersBodies; //Field offset: 0x10
	private static readonly HashSet<PhysicsBodyId> _ignoreBodies; //Field offset: 0x18

	private static GrenadeExtensions() { }

	public static Vector3 CalculateGrenadeThrowPosition(in Vector3 characterPosition, in Vector3 characterRightVector, float crouchModifier, BattleCharacterConfig battleCharacterConfig) { }

	public static Vector3 CalculateGrenadeThrowVelocity(in Vector3 lookDirection, in Vector3 characterRightVector) { }

	public static ValueTuple<Boolean, Single, Vector3> CalculateInstantBlindInfoForBattleCharacterNarrowPhase(PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxes, RaycastModel raycastModel, WorldEntitiesModel worldEntitiesModel, in Vector3 searchPosition, float searchRadius, BattleCharacterModel battleCharacter) { }

	public static ValueTuple<Boolean, Single, Vector3> CalculateInstantDamageInfoForBattleCharacterNarrowPhase(PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxes, RaycastModel raycastModel, WorldEntitiesModel worldEntitiesModel, in Vector3 searchPosition, float searchRadius, BattleCharacterModel battleCharacter) { }

	private static void CalculateNarrowPhaseRaycastParams(BattleCharacterModel battleCharacter, HitBoxData[] hitBoxesNodes, HitBoxPartData[] hitBoxesParts, HitBoxShapesData hitBoxShapes, WorldEntitiesModel worldEntitiesModel, HashSet<PhysicsBodyId> ignoreBodies, out Vector3 raycastTarget) { }

	public static bool CalculatePeriodDamageInfoForBattleCharacterNarrowPhase(in Vector3 searchPosition, float searchRadius, BattleCharacterModel battleCharacter) { }

	public static bool CanInstantBlindCharacter(PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxes, RaycastModel raycastModel, WorldEntitiesModel worldEntitiesModel, in Vector3 searchPosition, float searchRadius, BattleCharacterModel characterModel) { }

	public static bool CanInstantDamageCharacter(PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxes, RaycastModel raycastModel, WorldEntitiesModel worldEntitiesModel, in Vector3 searchPosition, float searchRadius, BattleCharacterModel characterModel) { }

	public static bool CanPeriodDamageCharacter(in Vector3 searchPosition, float searchRadius, BattleCharacterModel characterModel) { }

	public static void DebugBattleCharactersInstantBlindEffect(PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxes, RaycastModel raycastModel, PhysicsBodiesModel physicsBodiesModel, WorldEntitiesModel worldEntitiesModel, in Vector3 searchPosition, float searchRadius, Func<BattleCharacterModel, BattleCharacterModel> serverToSimulatedFunc, List<ValueTuple`2<Boolean, Vector3>> battleCharactersResult) { }

	public static void DebugBattleCharactersInstantDamage(PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxes, RaycastModel raycastModel, PhysicsBodiesModel physicsBodiesModel, WorldEntitiesModel worldEntitiesModel, in Vector3 searchPosition, float searchRadius, Func<BattleCharacterModel, BattleCharacterModel> serverToSimulatedFunc, List<ValueTuple`2<Boolean, Vector3>> battleCharactersResult) { }

	public static bool IsCanTriggerGrenadeWithHeavyEffects(GrenadeTriggerModel trigger, PhysicsQueueData<GrenadeTriggerHeavyEffectItem> heavyEffectsQueue, int expectedHeavyEffectsTotalCount) { }

	public static bool IsCanTriggerGrenadeWithLightEffects(GrenadeTriggerModel trigger) { }

	private static bool IsPossibleAddBattleCharacterToBroadPhaseResult(BattleCharacterModel battleCharacter) { }

	public static void MakeGrenadeSleep(long now, GrenadeTransformModel transform, VelocityModel sourceVelocity, IPrimitiveModel<Int64> sourceTs, GrenadeFlyPhysicsModel flyPhysics) { }

	public static void SearchBattleCharactersForInstantBlindEffectBroadPhase(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, WorldEntitiesModel worldEntitiesModel, in Vector3 searchPosition, float searchRadius, HashSet<PhysicsBodyId> battleCharactersBodiesResult) { }

	public static void SearchEntitiesForInstantDamageBroadPhase(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, WorldEntitiesModel worldEntitiesModel, in Vector3 searchPosition, float searchRadius, HashSet<PhysicsBodyId> battleCharactersBodiesResult, HashSet<PhysicsBodyId> nonBattleCharactersBodiesResult) { }

	public static void SearchEntitiesForPeriodDamageBroadPhase(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, WorldEntitiesModel worldEntitiesModel, in Vector3 searchPosition, float searchRadius, HashSet<PhysicsBodyId> battleCharactersBodiesResult, HashSet<PhysicsBodyId> nonBattleCharactersBodiesResult) { }

	private static bool TryAddBattleCharacterFromHideObjectToBroadPhaseResult(PhysicsBodiesModel physicsBodiesModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodyId bodyId, HashSet<PhysicsBodyId> battleCharactersBodiesResult) { }

	private static bool TryAddBattleCharacterFromVehicleToBroadPhaseResult(PhysicsBodiesModel physicsBodiesModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodyId bodyId, HashSet<PhysicsBodyId> battleCharactersBodiesResult) { }

	private static bool TryAddBattleCharacterToBroadPhaseResult(PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId bodyId, HashSet<PhysicsBodyId> battleCharactersBodiesResult) { }

}

