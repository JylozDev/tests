namespace Game.Battle.Markers;

public class MarkersUpdater : IUpdater
{
	private const float _aimingDistanceHide = 0,03; //Field offset: 0x0
	private const float _minAlpha = 0; //Field offset: 0x0
	private const float _maxAlpha = 1; //Field offset: 0x0
	private const float _minViewport = 0; //Field offset: 0x0
	private const float _maxViewport = 1; //Field offset: 0x0
	private const float _minPingLineRotation = -45; //Field offset: 0x0
	private const float _maxPingLineRotation = 45; //Field offset: 0x0
	private const float _pingLineSizeToEndLerpRotation = 25; //Field offset: 0x0
	private const float _pingLineSizeStartToLerpRotation = 50; //Field offset: 0x0
	private const int _iterations = 3; //Field offset: 0x0
	private const float _pushFactor = 0,45; //Field offset: 0x0
	private readonly HashSet<Marker> _alwaysShowAtLeastOneClosestMarkerGroup; //Field offset: 0x10
	private readonly HashSet<Marker> _visibleInAimMarkerGroup; //Field offset: 0x18
	private readonly MarkerViewDescriptions _markerViewDescriptions; //Field offset: 0x20
	private readonly MarkerFadeByTimerViewDescription _markerFadeByTimerViewDescription; //Field offset: 0x28
	private readonly GrenadeViewDescriptions _grenadeViewDescriptions; //Field offset: 0x30
	private readonly SoundMarkerViewDescriptions _soundMarkerViewDescriptions; //Field offset: 0x38
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x40
	private readonly UserColorViewDescriptions _userColorViewDescriptions; //Field offset: 0x48
	private readonly MarkersModel _markersModel; //Field offset: 0x50
	private readonly BattleCameraModel _cameraModel; //Field offset: 0x58
	private readonly Camera _camera; //Field offset: 0x60
	private readonly RectTransform _rectCanvas; //Field offset: 0x68
	private readonly RectTransform _markerParent; //Field offset: 0x70
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x78
	private readonly MapMarkerViewDescriptions _mapMarkerViewDescriptions; //Field offset: 0x80
	private readonly INow _now; //Field offset: 0x88
	private readonly DeviceModel _deviceModel; //Field offset: 0x90
	private readonly HudSortedViewsModel _hudSortedViewsModel; //Field offset: 0x98
	private readonly List<IMarkerModel> _markerModels; //Field offset: 0xA0
	private readonly BidirectionalDictionary<IMarkerModel, SortedView> _sortedViews; //Field offset: 0xA8
	private readonly Dictionary<IMarkerModel, IDisposableContent`1<MarkerView>> _defaultMarkerViews; //Field offset: 0xB0
	private readonly Dictionary<IMarkerModel, IDisposableContent`1<ProgressMarkerView>> _progressMarkerViews; //Field offset: 0xB8
	private readonly Dictionary<IMarkerModel, IDisposableContent`1<CapturePointMarkerView>> _capturePointMarkerViews; //Field offset: 0xC0
	private readonly Dictionary<IMarkerModel, IDisposableContent`1<PingMarkerView>> _pingMarkerViews; //Field offset: 0xC8
	private readonly Dictionary<IMarkerModel, IDisposableContent`1<LocationEventMarkerView>> _locationEventMarkerViews; //Field offset: 0xD0
	private readonly Dictionary<IMarkerModel, IDisposableContent`1<ScreamMarkerView>> _screamMarkerViews; //Field offset: 0xD8
	private readonly Dictionary<IMarkerModel, IDisposableContent`1<SpectatorMarkerView>> _spectatorMarkerViews; //Field offset: 0xE0
	private readonly Dictionary<IMarkerModel, IDisposableContent`1<GrenadeMarkerView>> _grenadeMarkerViews; //Field offset: 0xE8
	private readonly Dictionary<IMarkerModel, IDisposableContent`1<SoundMarkerView>> _soundMarkerViews; //Field offset: 0xF0
	private readonly Dictionary<Marker, Int32> _markerCounts; //Field offset: 0xF8
	private readonly Dictionary<Radius, Int32> _soundMarkerCounts; //Field offset: 0x100
	private readonly HashSet<IMarkerModel> _disabledMarkers; //Field offset: 0x108
	private readonly List<IMarkerModel> _removingMarkers; //Field offset: 0x110
	private readonly ColorPartyViewDescription _partyColor; //Field offset: 0x118
	private readonly RaycastHit[] _firstLookMarkerRaycasts; //Field offset: 0x120
	private readonly float _markerSizeYNormalized; //Field offset: 0x128
	private readonly float _markerSizeXSqrNormalized; //Field offset: 0x12C
	private readonly float _markerSizeXNormalized; //Field offset: 0x130
	private readonly List<ValueTuple`3<MarkerView, Vector2, Boolean>> _markersToResolveCollision; //Field offset: 0x138
	private IMarkerModel _closestMarkerModelInCaseWhenNoMarkersAreVisible; //Field offset: 0x140

	public MarkersUpdater(BattleScreenContent battleScreenContent, UserColorViewDescriptions userColorViewDescriptions, MarkersModel markersModel, BattleCameraModel cameraModel, Camera camera, RectTransform rectCanvas, RectTransform markerParent, IBattleEntitiesModel battleEntitiesModel, MapMarkerViewDescriptions mapMarkerViewDescriptions, INow now, DeviceModel deviceModel, IRegisterDisposable registerDisposable, HudSortedViewsModel hudSortedViewsModel) { }

	[CompilerGenerated]
	private void <.ctor>b__51_0() { }

	private void CreateMarkers() { }

	private void DisposeMarker(IMarkerModel model) { }

	private float FadeAlpha(float currentAlpha, float fadeTime, float minAlpha = 0) { }

	private PaletteColor GetColor(IMarkerModel model, MarkerViewDescription viewDescription) { }

	private float GetDistance(IMarkerModel markerModel) { }

	private Vector2 GetPosition(IMarkerModel model, MarkerViewDescription markerViewDescription, out Vector2 canvasNormalizedPosition, out float markerRotation, out bool isInVisibleZone) { }

	private float IncreaseAlpha(float currentAlpha, float fadeTime, float maxAlpha = 1) { }

	private void LimitMarkers() { }

	private void RemoveMarkers() { }

	private void ResolveCollisions() { }

	private static double SqrDistance(Vector2 a, Vector2 b) { }

	public override void Update() { }

	private float UpdateAlphaWithAim(Vector2 canvasNormalizedPosition, float currentAlpha) { }

	private void UpdateFirstLookMarker(IFirstLookMarkerModel firstLookMarkerModel) { }

	private void UpdateGrenadeMarker(GrenadeMarkerModel model, GrenadeMarkerView view, GrenadeViewDescription viewDescription, bool insideEllipse) { }

	private void UpdateLine(bool inScreen, Vector3 markerDataPosition, PingMarkerView markerView, Vector2 position, float distance) { }

	private void UpdateMarkerAlpha(int distance, bool inScreen, Vector2 canvasNormalizedPosition, MarkerView view, IMarkerModel markerModel, out bool isVisible, out bool isVisibleByAlpha) { }

	private void UpdateMarkers() { }

	private void UpdateSoundMarker(SoundMarkerModel model, SoundMarkerView view, float rotation) { }

}

