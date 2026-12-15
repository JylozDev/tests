namespace Game.Battle.Entities.Helicopter.Updaters;

public class HelicopterWheelsSuspensionLengthUpdater : IUpdater
{
	private readonly HelicopterClientModel _clientModel; //Field offset: 0x10
	private readonly HelicopterWheelsModel _wheelsModel; //Field offset: 0x18
	private readonly TimelineSnapshotsData<HelicopterTimelineData> _snapshotsModel; //Field offset: 0x20
	private readonly TimelineExtrapolationsData<HelicopterTimelineData> _extrapolationModel; //Field offset: 0x28
	private readonly TimelineTimeOffsetModel _timeOffset; //Field offset: 0x30

	public HelicopterWheelsSuspensionLengthUpdater(HelicopterClientModel clientModel, HelicopterWheelsModel wheelsModel, TimelineSnapshotsData<HelicopterTimelineData> snapshotsModel, TimelineExtrapolationsData<HelicopterTimelineData> extrapolationModel) { }

	public override void Update() { }

}

