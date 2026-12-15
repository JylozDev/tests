namespace Game.Battle.Entities.SecurityAlarm;

public class BattleAlarmMarkersModelUpdater : IUpdater
{
	private readonly long _fadeDelay; //Field offset: 0x10
	private readonly BattleAlarmMarkersModel _alarmsModel; //Field offset: 0x18
	private readonly MarkersModel _markersModel; //Field offset: 0x20
	private readonly MapMarkersModel _mapMarkersModel; //Field offset: 0x28
	private readonly CompassMarkersModel _compassMarkersModel; //Field offset: 0x30
	private readonly MapBuildingsModel _mapBuildingsModel; //Field offset: 0x38
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"markerModel", "mapMarkerModel", "compassMarkerModel"})]
	private readonly Dictionary<Vector3, ValueTuple`3<TimerAlphaMarkerModel, TimerAlphaMapMarkerModel, CompassAlarmMarkerModel>> _activeAlarms; //Field offset: 0x40

	public BattleAlarmMarkersModelUpdater(BattleModel battleModel, long fadeDelay, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__7_0() { }

	private void AddOrUpdateMarker(Vector3 position, long startTs, long duration) { }

	private void RefreshActiveAlarm(Vector3 positionToRefresh) { }

	private void RemoveMarker(Vector3 positionToRefresh) { }

	public override void Update() { }

}

