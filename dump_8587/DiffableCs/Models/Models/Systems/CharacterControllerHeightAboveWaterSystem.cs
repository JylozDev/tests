namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"entityId", "character", "crouch", "knockout", "enteredDeepWaterEvent"})]
public class CharacterControllerHeightAboveWaterSystem : System<ValueTuple`5<Int32, CharacterControllerModel, CrouchModel, KnockoutModel, IEventModel>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38
	private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel; //Field offset: 0x40
	private readonly IPhysicsDebugModel _physicsDebugModel; //Field offset: 0x48

	public CharacterControllerHeightAboveWaterSystem(PhysicsSceneModel physicsSceneModel, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel) { }

	protected virtual void Tick(ITick tick) { }

	private static void WriteCharacterCapsuleStateToDebug(PhysicsDebugBattleCharacterHeightAboveWaterTickData physicsDebug, CharacterControllerModel character) { }

	private static void WriteCharacterHeightAboveWaterToDebug(PhysicsDebugBattleCharacterHeightAboveWaterTickData physicsDebug, CharacterControllerModel character, float characterTopPointY, float characterHeightAboveWater) { }

	private static void WriteDeepWaterByCrouchToDebug(PhysicsDebugBattleCharacterHeightAboveWaterTickData physicsDebug, CharacterControllerModel character, float characterHeightAboveWater) { }

	private static void WriteDeepWaterByKnockoutToDebug(PhysicsDebugBattleCharacterHeightAboveWaterTickData physicsDebug) { }

	private static void WritePhysicsStateToDebug(PhysicsDebugBattleCharacterHeightAboveWaterTickData physicsDebug, PhysicsSceneModel physicsSceneModel, CharacterControllerModel character) { }

	private static void WriteResultToDebug(PhysicsDebugBattleCharacterHeightAboveWaterTickData physicsDebug, CharacterControllerModel character) { }

	private static void WriteWaterFoundToDebug(PhysicsDebugBattleCharacterHeightAboveWaterTickData physicsDebug, CharacterControllerModel character) { }

}

