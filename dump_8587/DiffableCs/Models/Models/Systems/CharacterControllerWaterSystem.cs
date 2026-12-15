namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"entityId", "character"})]
public class CharacterControllerWaterSystem : System<ValueTuple`2<Int32, CharacterControllerModel>>
{
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x38
	private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel; //Field offset: 0x40
	private readonly IPhysicsDebugModel _physicsDebugModel; //Field offset: 0x48

	public CharacterControllerWaterSystem(WorldEntitiesModel worldEntitiesModel, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel) { }

	protected virtual void Tick(ITick tick) { }

	private bool TryGetWater(CharacterControllerModel character, PhysicsDebugBattleCharacterWaterTickData physicsDebug, out float waterSurfacePlaneDistance) { }

	private static void WriteWaterZoneByCollisionToDebug(PhysicsDebugBattleCharacterWaterTickData physicsDebug, CharacterControllerModel character, float waterZoneSurfacePlaneDistance) { }

	private static void WriteWaterZoneBySphereCastToDebug(PhysicsDebugBattleCharacterWaterTickData physicsDebug, CharacterControllerModel character, float waterZoneSurfacePlaneDistance) { }

	private static void WriteWaterZoneResultToDebug(PhysicsDebugBattleCharacterWaterTickData physicsDebug, bool waterFound, float waterZoneSurfacePlaneDistance) { }

}

