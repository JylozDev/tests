namespace Game.Battle.Prediction.Updaters;

public class EntityDeadReckoningUpdater : IUpdater
{
	private readonly EntityDeadReckoningModel _deadReckoningModel; //Field offset: 0x0
	private readonly TimelineTimeOffsetModel _timeOffsetModel; //Field offset: 0x0
	private readonly TimelineSnapshotsData<T> _snapshots; //Field offset: 0x0
	private readonly TimelineExtrapolationsData<T> _extrapolations; //Field offset: 0x0
	private readonly Interpolation<T> _interpolation; //Field offset: 0x0
	private readonly CastToPhysicsBodyData<T> _castToPhysicsBodyData; //Field offset: 0x0
	private readonly TimeModel _time; //Field offset: 0x0
	private long _prevTs; //Field offset: 0x0

	public EntityDeadReckoningUpdater`1(EntityDeadReckoningModel deadReckoningModel, TimelineTimeOffsetModel timeOffsetModel, TimelineSnapshotsData<T> snapshots, TimelineExtrapolationsData<T> extrapolations, Interpolation<T> interpolation, CastToPhysicsBodyData<T> castToPhysicsBodyData, TimeModel time, VehicleTransformModel transformModel, VelocityModel angularVelocity, VelocityModel linearVelocity) { }

	[Conditional("DEVELOP")]
	private void AssertDeadReckoningUpdateNextTsBlend(float blend) { }

	private void RecalculateDeadReckoningStateByNextTs(EntityDeadReckoningModel model, long nextTs, in PhysicsBodyTimelineData nextData) { }

	private void RecalculateDeadReckoningStateByPrevTs(EntityDeadReckoningModel model, long prevTs, in PhysicsBodyTimelineData prevData) { }

	public override void Update() { }

	private void UpdateDeadReckoningState(EntityDeadReckoningModel model, long prevTs, in PhysicsBodyTimelineData prevData, long nextTs, in PhysicsBodyTimelineData nextData) { }

}

