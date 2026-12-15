namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "character", "jumpStartVelocityY", "battleCharacterDamageZone"})]
public class CharacterControllerExtraVerticalVelocitySystem : System<ValueTuple`4<Int32, CharacterControllerModel, Single, BattleCharacterDamageZoneModel>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38
	private readonly float _tickDeltaTime; //Field offset: 0x40
	private readonly IEventsSet<CharacterControllerAirVelocityYChangedEvent> _airVelocityYChangeEvents; //Field offset: 0x48
	private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel; //Field offset: 0x50
	private readonly IPhysicsDebugModel _physicsDebugModel; //Field offset: 0x58

	public CharacterControllerExtraVerticalVelocitySystem(PhysicsSceneModel physicsSceneModel, float tickDeltaTime, IEventsSet<CharacterControllerAirVelocityYChangedEvent> airVelocityYChangeEvents, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel) { }

	private void RecalculateAirVelocityYByDamageZone(BattleCharacterDamageZoneModel battleCharacterDamageZone, float airVelocityY, float airIntegratedVelocityY, out float newAirVelocityY, out float newAirIntegratedVelocityY) { }

	private void RecalculateAirVelocityYByGravity(CharacterControllerModel character, float gravity, float oldAirVelocityY, out float newAirVelocityY, out float newAirIntegratedVelocityY) { }

	private void SetAirVelocityY(CharacterControllerModel character, float airVelocityY, float airIntegratedVelocityY, bool waterSoftCollisionCorrection, PhysicsDebugBattleCharacterTickData physicsDebug) { }

	protected virtual void Tick(ITick tick) { }

	private bool TryRecalculateAirVelocityYForWaterSoftCollision(CharacterControllerModel character, float gravity, float airVelocityY, float airIntegratedVelocityY, out float newAirVelocityY, out float newAirIntegratedVelocityY) { }

	private void UpdateAirMovementVerticalVelocity(CharacterControllerModel character, BattleCharacterDamageZoneModel battleCharacterDamageZone, PhysicsDebugBattleCharacterTickData physicsDebug) { }

	private void UpdateDisabledMovementVerticalVelocity(CharacterControllerModel character, PhysicsDebugBattleCharacterTickData physicsDebug) { }

	private void UpdateGroundMovementVerticalVelocity(CharacterControllerModel character, PhysicsDebugBattleCharacterTickData physicsDebug) { }

	private void UpdateStartJumpMovementVerticalVelocity(CharacterControllerModel character, float jumpStartVelocityY, PhysicsDebugBattleCharacterTickData physicsDebug) { }

	private void UpdateSwimmingMovementVerticalVelocity(CharacterControllerModel character, PhysicsDebugBattleCharacterTickData physicsDebug) { }

	private static void WriteVelocityDataToDebug(PhysicsDebugBattleCharacterTickData physicsDebug, CharacterMovementType movementType, float airVelocityY, float airIntegratedVelocityY) { }

	private static void WriteVerticalVelocityChangeEventDataToDebug(PhysicsDebugBattleCharacterTickData physicsDebug, ref CharacterControllerAirVelocityYChangedEvent eventData) { }

}

