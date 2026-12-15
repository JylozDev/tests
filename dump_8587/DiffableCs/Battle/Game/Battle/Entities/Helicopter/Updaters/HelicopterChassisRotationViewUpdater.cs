namespace Game.Battle.Entities.Helicopter.Updaters;

public class HelicopterChassisRotationViewUpdater : IUpdater
{
	private readonly HelicopterWheelsModel _wheelsServerModel; //Field offset: 0x10
	private readonly HelicopterChassisView _leftChassisView; //Field offset: 0x18
	private readonly HelicopterChassisView _rightChassisView; //Field offset: 0x20
	private readonly VehiclePhysicsDataModel _physicsDataModel; //Field offset: 0x28
	private readonly TimelineTimeOffsetModel _timelineTimeOffset; //Field offset: 0x30
	private readonly TimelineSnapshotsData<HelicopterTimelineData> _timelineSnapshots; //Field offset: 0x38
	private readonly TimelineExtrapolationsData<HelicopterTimelineData> _timelineExtrapolations; //Field offset: 0x40
	private readonly Single[] _floatData; //Field offset: 0x48

	public HelicopterChassisRotationViewUpdater(HelicopterWheelsModel wheelsServerModel, HelicopterChassisView leftChassisView, HelicopterChassisView rightChassisView, VehiclePhysicsDataModel physicsDataModel, TimelineTimeOffsetModel timelineTimeOffset, TimelineSnapshotsData<HelicopterTimelineData> timelineSnapshots, TimelineExtrapolationsData<HelicopterTimelineData> timelineExtrapolations) { }

	private float CalculateChassisRotation(float forwardSpringLength, float backwardSpringLength, in Vector3 chassisLinkPoint, in Vector3 chassisBottomPoint, float oldRotation, bool inverseRotation) { }

	public override void Update() { }

}

