namespace Game.Battle.Entities.KinematicObjectsController.Updaters;

public class KinematicObjectsControllerClientModelUpdater : IUpdater
{
	private const float _normalizedPositionLerpSpeedModifier = 2; //Field offset: 0x0
	private const float _normalizedPositionStartLerpTreshold = 0,75; //Field offset: 0x0
	private const float _normalizedPositionStopLerpEps = 0,01; //Field offset: 0x0
	private readonly IKinematicObjectsControllerStateModel _serverStateModel; //Field offset: 0x10
	private readonly KinematicObjectsControllerDescription _description; //Field offset: 0x18
	private readonly TimelineSnapshotsData<KinematicObjectsControllerTimelineData> _timelineSnapshots; //Field offset: 0x20
	private readonly TimelineExtrapolationsData<KinematicObjectsControllerTimelineData> _timelineExtrapolations; //Field offset: 0x28
	private readonly KinematicObjectsControllerClientModel _kinematicObjectsControllerClientModel; //Field offset: 0x30
	private readonly KinematicObjectsControllerNormalizedPositionModel _normalizedPositionModel; //Field offset: 0x38
	private readonly TimeModel _timeModel; //Field offset: 0x40
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x48
	private readonly float _normalizedPositionMaxChangeSpeed; //Field offset: 0x50
	private readonly long _normalizedPositionLerpMaxDuration; //Field offset: 0x58
	private readonly bool _isLocationKinematicObjectsController; //Field offset: 0x60

	public KinematicObjectsControllerClientModelUpdater(KinematicObjectsControllerModel kinematicObjectsControllerModel, KinematicObjectsControllerClientModel kinematicObjectsControllerClientModel, TimeModel timeModel, IBattleEntitiesModel battleEntitiesModel, LocationDescription locationDescription) { }

	private float CalculateNormalizedPosition(bool isLerpStateActive, float previousNormalizedPosition, float targetNormalizedPosition) { }

	private ValueTuple<Single, KinematicObjectMovementStateDescription> CalculateTargetNormalizedPositionAndState(long ts) { }

	private ValueTuple<Boolean, Int64> GetLerpState(bool previousIsLerpStateActive, long previousLerpStateEndTs, long drawTs, float previousNormalizedPosition, float targetNormalizedPosition) { }

	public override void Update() { }

}

