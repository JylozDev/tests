namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"entityId", "character"})]
public class CharacterControllerWaterCheckByCollisionsSystem : System<ValueTuple`2<Int32, CharacterControllerModel>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38
	private readonly IWorldWaterZonesModel _worldWaterZones; //Field offset: 0x40
	private readonly WorldTickData _worldTickData; //Field offset: 0x48
	private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel; //Field offset: 0x50
	private readonly IPhysicsDebugModel _physicsDebugModel; //Field offset: 0x58

	public CharacterControllerWaterCheckByCollisionsSystem(PhysicsSceneModel physicsSceneModel, IWorldWaterZonesModel worldWaterZones, WorldTickData worldTickData, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel) { }

	protected virtual void Tick(ITick tick) { }

	private static void WritePhysicsStateToDebug(PhysicsDebugBattleCharacterWaterCheckByCollisionsTickData physicsDebug, PhysicsSceneModel physicsSceneModel, PhysicsBodyId bodyId) { }

	private static void WriteResultToDebug(PhysicsDebugBattleCharacterWaterCheckByCollisionsTickData physicsDebug, int waterEntityId, float waterSurfacePlaneDistance) { }

	private static void WriteStateToDebug(PhysicsDebugBattleCharacterWaterCheckByCollisionsTickData physicsDebug, CharacterControllerStateDescription characterState, bool isWaterCheckState) { }

}

