namespace Game.Battle.LocationEvents;

public class LocationEventMapMarkerUpdater : IUpdater
{
	private readonly LocationEventsViewDescription _locationEventsViewDescription; //Field offset: 0x10
	private readonly INow _time; //Field offset: 0x18
	private readonly LocationEventModel _locationEventModel; //Field offset: 0x20
	private readonly MapMarkersModel _mapMarkersModel; //Field offset: 0x28
	private readonly MarkersModel _markersModel; //Field offset: 0x30
	private readonly List<LocationEventMapMarkerModel> _mapMarkerModels; //Field offset: 0x38
	private readonly List<LocationEventMarkerModel> _markerModels; //Field offset: 0x40
	private IRegisterDisposable _disposable; //Field offset: 0x48
	private bool _isShowings; //Field offset: 0x50
	private bool _isPreparing; //Field offset: 0x51

	public LocationEventMapMarkerUpdater(BattleModel battleModel, LocationEventsViewDescription locationEventsViewDescription, INow time, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__10_0() { }

	[CompilerGenerated]
	private void <RecreateMarkers>b__12_0() { }

	private Vector3 GetMarkerPosition(Vector3 vector3) { }

	private Marker GetMarkerType() { }

	private void RecreateMarkers() { }

	public override void Update() { }

}

