namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "character", "groundedEvent"})]
public class CharacterControllerMovementTypeSystem : System<ValueTuple`3<Int32, CharacterControllerModel, IEventModel>>
{
	private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel; //Field offset: 0x38
	private readonly IPhysicsDebugModel _physicsDebugModel; //Field offset: 0x40

	public CharacterControllerMovementTypeSystem(PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel) { }

	private CharacterMovementType GetCharacterMovementType(CharacterControllerModel character, IEventModel groundedEvent) { }

	protected virtual void Tick(ITick tick) { }

	private static void WriteMovementTypeToDebug(PhysicsDebugBattleCharacterTickData physicsDebug, CharacterMovementType movementType) { }

}

