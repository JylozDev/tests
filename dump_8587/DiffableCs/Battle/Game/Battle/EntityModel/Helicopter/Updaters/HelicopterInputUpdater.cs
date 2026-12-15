namespace Game.Battle.EntityModel.Helicopter.Updaters;

public class HelicopterInputUpdater : IUpdater
{
	private readonly HelicopterThrustInputClientModel _thrustInputClientModel; //Field offset: 0x10
	private readonly TimelineTimeOffsetModel _timelineTimeOffset; //Field offset: 0x18
	private readonly TimelineSnapshotsData<HelicopterTimelineData> _timelineSnapshots; //Field offset: 0x20
	private readonly TimelineExtrapolationsData<HelicopterTimelineData> _timelineExtrapolations; //Field offset: 0x28

	public HelicopterInputUpdater(HelicopterThrustInputClientModel thrustInputClientModel, TimelineTimeOffsetModel timelineTimeOffset, TimelineSnapshotsData<HelicopterTimelineData> timelineSnapshots, TimelineExtrapolationsData<HelicopterTimelineData> timelineExtrapolations) { }

	private float GetServerThrustInput(long ts) { }

	public override void Update() { }

}

