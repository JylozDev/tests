namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "bodyId", "transform", "battleCharacterDamageZone"})]
public class BattleCharacterDamageZoneCollisionSystem : System<ValueTuple`4<Int32, BodyIdModel, ITransformModel, BattleCharacterDamageZoneModel>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x40
	private readonly IBattleSystemsAnalyticsModel _analytics; //Field offset: 0x48
	private readonly List<PhysicsBodyId> _touchingBodiesResult; //Field offset: 0x50

	public BattleCharacterDamageZoneCollisionSystem(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, IBattleSystemsAnalyticsModel analytics) { }

	protected virtual void Tick(ITick tick) { }

}

