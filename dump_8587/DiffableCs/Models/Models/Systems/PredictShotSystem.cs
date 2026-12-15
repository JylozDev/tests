namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "shotResult", "shotEvent", "shotArgs", "random", "aiming", "shotDebugInfoModel", "indexRollback", "fireModel", null, null})]
public class PredictShotSystem : System<ValueTuple`8<PhysicsBodyId, ShotResultModel, IEventModel, ShotArgsModel, RandomModel, AimingModel, IShotDebugInfoModel, ValueTuple`2<IPrimitiveModel`1<Int64>, FireModel>>>
{
	private readonly PhysicsSceneModel _sceneModel; //Field offset: 0x38
	private readonly HitBoxesModel _hitBoxesModel; //Field offset: 0x40
	private readonly LastSimulatedTickModel _lastSimulatedTickModel; //Field offset: 0x48
	private readonly RaycastModel _raycastModel; //Field offset: 0x50
	private readonly IInterpolatedHitBoxes _interpolatedHitBoxes; //Field offset: 0x58
	private readonly RaycastResult _raycastResult; //Field offset: 0x60

	public PredictShotSystem(PhysicsSceneModel sceneModel, HitBoxesModel hitBoxesModel, LastSimulatedTickModel lastSimulatedTickModel, RaycastModel raycastModel, IInterpolatedHitBoxes interpolatedHitBoxes) { }

	private HitBoxesData GetHitBoxesData(long simulatedTickIndex, long shotSimulatedTimeOffset, long tickPeriod) { }

	protected virtual void Tick(ITick tick) { }

}

