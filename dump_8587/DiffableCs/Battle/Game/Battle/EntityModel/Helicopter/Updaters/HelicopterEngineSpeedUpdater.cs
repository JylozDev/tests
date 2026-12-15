namespace Game.Battle.EntityModel.Helicopter.Updaters;

public class HelicopterEngineSpeedUpdater : IUpdater
{
	private readonly HelicopterEngineClientModel _engineClientModel; //Field offset: 0x10
	private readonly VehicleEngineModel _engineServerModel; //Field offset: 0x18
	private readonly TimelineTimeOffsetModel _timelineTimeOffset; //Field offset: 0x20
	private readonly TimelineSnapshotsData<HelicopterTimelineData> _timelineSnapshots; //Field offset: 0x28
	private readonly TimelineExtrapolationsData<HelicopterTimelineData> _timelineExtrapolations; //Field offset: 0x30
	private readonly AnimationCurve _engineSpeedCurve; //Field offset: 0x38

	public HelicopterEngineSpeedUpdater(HelicopterEngineClientModel engineClientModel, VehicleEngineModel engineServerModel, TimelineTimeOffsetModel timelineTimeOffset, TimelineSnapshotsData<HelicopterTimelineData> timelineSnapshots, TimelineExtrapolationsData<HelicopterTimelineData> timelineExtrapolations, AnimationCurve engineSpeedCurve) { }

	private float GetServerNormalizedSpeed(long ts) { }

	public override void Update() { }

}

