namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "character", "physicsContactEvents"})]
public class CharacterControllerAirObstaclesSystem : System<ValueTuple`3<Int32, CharacterControllerModel, IEventsSet`1<BattleCharacterContactEventData>>>
{
	private const float _eps = 1E-05; //Field offset: 0x0
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38
	private readonly float _tickDeltaTime; //Field offset: 0x40
	private readonly IEventsSet<CharacterControllerAirVelocityYChangedEvent> _airVelocityYChangeEvents; //Field offset: 0x48
	private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel; //Field offset: 0x50
	private readonly IPhysicsDebugModel _physicsDebugModel; //Field offset: 0x58

	public CharacterControllerAirObstaclesSystem(PhysicsSceneModel physicsSceneModel, float tickDeltaTime, IEventsSet<CharacterControllerAirVelocityYChangedEvent> airVelocityYChangeEvents, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel) { }

	protected virtual void Tick(ITick tick) { }

	private void UpdateCharacterAirVelocityY(CharacterControllerModel character, IEventsSet<BattleCharacterContactEventData> physicsContactEvents, in Vector3 recalculatedByPhysicsLinearVelocity, PhysicsDebugBattleCharacterTickData physicsDebug) { }

	private void UpdateCharacterHorizontalVelocity(CharacterControllerModel character, in Vector3 recalculatedByPhysicsLinearVelocity) { }

	private static void WriteVerticalVelocityChangeEventDataToDebug(PhysicsDebugBattleCharacterTickData physicsDebug, ref CharacterControllerAirVelocityYChangedEvent eventData) { }

}

