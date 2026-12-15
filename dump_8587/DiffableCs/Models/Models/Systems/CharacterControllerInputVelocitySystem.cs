namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "character", "moveSpeedModel", "movementInertiaDisabledByCheat", "groundedEvent", "battleCharacterDamageZone"})]
public class CharacterControllerInputVelocitySystem : System<ValueTuple`6<Int32, CharacterControllerModel, MoveSpeedModel, IPrimitiveModel`1<Boolean>, IEventModel, BattleCharacterDamageZoneModel>>
{
	private readonly float _tickDeltaTime; //Field offset: 0x38
	private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel; //Field offset: 0x40
	private readonly IPhysicsDebugModel _physicsDebugModel; //Field offset: 0x48

	public CharacterControllerInputVelocitySystem(float tickDeltaTime, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel) { }

	private static void CalculateAirMovementInputVelocity(in Vector2 moveInput, in Vector3 velocityBasisX, in Vector3 velocityBasisZ, out Vector3 velocityDirection, out float velocityMagnitude) { }

	private static void CalculateDisabledMovementInputVelocity(out Vector3 velocityDirection, out float velocityMagnitude) { }

	private static void CalculateFlatMovementInputVelocityBasis(in Vector3 lookInput, out Vector3 velocityBasisX, out Vector3 velocityBasisY, out Vector3 velocityBasisZ) { }

	private static void CalculateGroundMovementInputVelocityBasis(in Vector3 lookInput, in Vector3 groundNormal, out Vector3 velocityBasisX, out Vector3 velocityBasisY, out Vector3 velocityBasisZ) { }

	private static void CalculateInertiaMovementInputVelocity(in Vector2 moveInput, MoveSpeedModel moveSpeedModel, float velocityModifier, in Vector3 lastVelocity, float velocityChangeMaxSpeedXPerTick, float velocityChangeMaxSpeedZPerTick, in Vector3 velocityBasisX, in Vector3 velocityBasisY, in Vector3 velocityBasisZ, PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug, out Vector3 velocityDirection, out float velocityMagnitude) { }

	private static void CalculateSimpleMovementInputVelocity(in Vector2 moveInput, MoveSpeedModel moveSpeedModel, float velocityModifier, in Vector3 velocityBasisX, in Vector3 velocityBasisZ, out Vector3 velocityDirection, out float velocityMagnitude) { }

	protected virtual void Tick(ITick tick) { }

	private static void UpdateAirMovementInputVelocity(CharacterControllerModel character, PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug) { }

	private static void UpdateBunnyHopMovementInputVelocity(CharacterControllerModel character, MoveSpeedModel moveSpeedModel, float velocityModifier, float dt, PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug) { }

	private static void UpdateDisabledMovementInputVelocity(CharacterControllerModel character, PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug) { }

	private static void UpdateGroundMovementInputVelocity(CharacterControllerModel character, MoveSpeedModel moveSpeedModel, float velocityModifier, float dt, PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug) { }

	private static void UpdateGroundMovementWithoutInertiaInputVelocity(CharacterControllerModel character, MoveSpeedModel moveSpeedModel, float velocityModifier, PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug) { }

	private static void UpdateLastInputVelocity(CharacterControllerModel character, IEventModel groundedEvent, PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug) { }

	private static void UpdateSwimmingMovementInputVelocity(CharacterControllerModel character, MoveSpeedModel moveSpeedModel, float velocityModifier, float dt, PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug) { }

	private static void UpdateSwimmingMovementWithoutInertiaInputVelocity(CharacterControllerModel character, MoveSpeedModel moveSpeedModel, float velocityModifier, PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug) { }

	private static void WriteCharacterMovementStateToDebug(PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug, CharacterControllerModel character) { }

	private static void WriteLastInputVelocityUpdateToDebug(PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug, in Vector3 lastInputVelocityBeforeUpdate, in Vector3 lastInputVelocityAfterUpdate) { }

	private static void WriteTargetVelocityDataToDebug(PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug, in Vector3 targetInputVelocityDirection, float targetInputVelocityMagnitude) { }

	private static void WriteVelocityBasisToDebug(PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug, in Vector3 velocityBasisX, in Vector3 velocityBasisY, in Vector3 velocityBasisZ) { }

	private static void WriteVelocityDataToDebug(PhysicsDebugCharacterControllerInputVelocitySystemTickData physicsDebug, CharacterControllerModel character) { }

}

