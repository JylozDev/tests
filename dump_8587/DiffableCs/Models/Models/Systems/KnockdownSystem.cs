namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "knockdown", "knockdownLeaveState"})]
public class KnockdownSystem : System<ValueTuple`3<PhysicsBodyId, KnockdownModel, KnockdownLeaveStateModel>>
{
	private readonly TeleportWorldModel _teleport; //Field offset: 0x38
	private readonly SafeZoneWorldModel _safeZone; //Field offset: 0x40
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x48
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x50

	public KnockdownSystem(TeleportWorldModel teleport, SafeZoneWorldModel safeZone, PhysicsBodiesModel physicsBodiesModel, PhysicsSceneModel physicsSceneModel) { }

	private void TeleportKnockedDownBattleCharacterToSafeZone(long now, PhysicsBodyId bodyId, bool canUseVerticalWarp) { }

	protected virtual void Tick(ITick tick) { }

}

