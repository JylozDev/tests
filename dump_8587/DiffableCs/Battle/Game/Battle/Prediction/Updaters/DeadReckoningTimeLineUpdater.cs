namespace Game.Battle.Prediction.Updaters;

public class DeadReckoningTimeLineUpdater : IUpdater
{
	private const int _externalSnapshotsBuffer = 10; //Field offset: 0x0
	private readonly Dictionary<Int32, CarModel> _cars; //Field offset: 0x10
	private readonly Dictionary<Int32, HelicopterModel> _helicopters; //Field offset: 0x18
	private readonly Dictionary<Int32, KinematicObjectsControllerModel> _kinematicObjectsControllers; //Field offset: 0x20
	private readonly Dictionary<Int32, GrenadeModel> _grenades; //Field offset: 0x28
	private readonly TimeModel _time; //Field offset: 0x30
	private readonly IDataTickModel _dataTickModel; //Field offset: 0x38
	private readonly PredictionSimulationModel _predictionSimulationModel; //Field offset: 0x40
	private long _lastSimulatedTickIndex; //Field offset: 0x48
	private long _lastDataTickIndex; //Field offset: 0x50

	public DeadReckoningTimeLineUpdater(Dictionary<Int32, CarModel> cars, Dictionary<Int32, HelicopterModel> helicopters, Dictionary<Int32, KinematicObjectsControllerModel> kinematicObjectsControllers, Dictionary<Int32, GrenadeModel> grenades, TimeModel time, IDataTickModel dataTickModel, PredictionSimulationModel predictionSimulationModel) { }

	private void HandleNewDataFromServer(int entityId, ITimelineDataModel<T> timelineData, TimelineSnapshotsData<T> snapshots, TimelineExtrapolationsData<T> extrapolations, Interpolation<T> interpolation, ErrorCorrectionInterpolation<T> errorCorrectionInterpolation, CalculateErrorType<T> calculateErrorType, bool isWarped) { }

	private void HandleNewSimulatedTick(TimelineSnapshotsData<T> snapshots) { }

	public override void Update() { }

}

