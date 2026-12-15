namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "character", "moveInput", "lookDirectionInput", "hasMovementIntention"})]
public class CharacterControllerInputSystem : System<ValueTuple`5<Int32, CharacterControllerModel, VectorInputModel, LookDirectionModel, IPrimitiveModel`1<Boolean>>>
{
	private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel; //Field offset: 0x38
	private readonly IPhysicsDebugModel _physicsDebugModel; //Field offset: 0x40

	public CharacterControllerInputSystem(PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel) { }

	protected virtual void Tick(ITick tick) { }

	private static void WriteInputToDebug(PhysicsDebugBattleCharacterTickData physicsDebug, in Vector2 moveInput, in Vector3 lookInput) { }

}

