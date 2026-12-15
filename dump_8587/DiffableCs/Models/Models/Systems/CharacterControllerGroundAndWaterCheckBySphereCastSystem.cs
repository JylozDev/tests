namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "character", "battleCharacterState", "knockdownModel"})]
public class CharacterControllerGroundAndWaterCheckBySphereCastSystem : System<ValueTuple`4<Int32, CharacterControllerModel, IBattleCharacterStateModel, KnockdownModel>>
{
	private const float _castLengthEps = 0,001; //Field offset: 0x0
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38
	private readonly float _tickDeltaTime; //Field offset: 0x40
	private readonly SphereCastModel _sphereCastModel; //Field offset: 0x48
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x50
	private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel; //Field offset: 0x58
	private readonly IPhysicsDebugModel _physicsDebugModel; //Field offset: 0x60
	private readonly SphereCastResult _sphereCastResult; //Field offset: 0x68

	public CharacterControllerGroundAndWaterCheckBySphereCastSystem(PhysicsSceneModel physicsSceneModel, float tickDeltaTime, SphereCastModel sphereCastModel, PhysicsBodiesModel physicsBodiesModel, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel) { }

	private float GetCastLength(CharacterControllerModel character, float castRadius) { }

	private float GetFallingCastLength(CharacterControllerModel character, float castRadius) { }

	private float GetGroundedCastLength(CharacterControllerModel character, float castRadius) { }

	protected virtual void Tick(ITick tick) { }

	private static void WriteGroundResultToDebug(PhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastTickData physicsDebug, in SphereCastHit hit) { }

	private static void WriteSphereCastDataToDebug(PhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastTickData physicsDebug, in Vector3 sphereCastFrom, in Vector3 sphereCastDirection, float sphereCastLengthDefault, float sphereCastRadiusDefault, float sphereCastLengthVsCharacter, float sphereCastRadiusVsCharacter) { }

	private static void WriteStateToDebug(PhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastTickData physicsDebug, CharacterControllerStateDescription characterState, bool isGroundAndWaterCheckState) { }

	private static void WriteWaterResultToDebug(PhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastTickData physicsDebug, in SphereCastHit hit, float waterSurfacePlaneDistance) { }

}

