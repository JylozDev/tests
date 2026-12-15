namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "fallDamageTrackRequest", "fallDamageRequest", "fallDamageTrack", "transform", "state"})]
public class FallDamageTrackSystem : System<ValueTuple`6<Int32, RequestModel`1<FallDamageTrackRequestDescription>, RequestModel`1<Single>, FallDamageTrackModel, ITransformModel, IBattleCharacterStateModel>>
{
	private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel; //Field offset: 0x38
	private readonly IPhysicsDebugModel _physicsDebugModel; //Field offset: 0x40

	public FallDamageTrackSystem(PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel) { }

	private static void InterruptTrack(FallDamageTrackModel fallDamageTrack) { }

	private static void StartTrack(FallDamageTrackModel fallDamageTrack, ITransformModel transform) { }

	private static void StopTrack(FallDamageTrackModel fallDamageTrack, RequestModel<Single> fallDamageRequest, ITransformModel transform, PhysicsDebugBattleCharacterTickData physicsDebug) { }

	protected virtual void Tick(ITick tick) { }

	private static void WriteFallDamageTrackStateToDebug(PhysicsDebugBattleCharacterTickData physicsDebug, FallDamageTrackModel fallDamageTrack) { }

	private static void WriteFallDamageTrackStopDistance(PhysicsDebugBattleCharacterTickData physicsDebug, float fallDamageTrackStopDistance) { }

}

