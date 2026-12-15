namespace Game.Realm.Map.HomeMarker;

public class RealmMarkersPositionUpdater : IUpdater
{
	private const int _iterations = 4; //Field offset: 0x0
	private const float _arrowBaseAngle = -90; //Field offset: 0x0
	private const float _homeMarkerBaseAngle = 0; //Field offset: 0x0
	private const float _homeMarkerSnapAngle = 45; //Field offset: 0x0
	private const float _markerSize = 55; //Field offset: 0x0
	private readonly RealmModel _realmModel; //Field offset: 0x10
	private readonly RealmGridView _realmGridView; //Field offset: 0x18
	private readonly RectTransform _screenParent; //Field offset: 0x20
	private readonly RectTransform _markersContainer; //Field offset: 0x28
	private readonly bool _needUseInfoPanelAsBorder; //Field offset: 0x30
	private readonly Camera _camera; //Field offset: 0x38
	private readonly List<RealmMapMarker> _activeMarkers; //Field offset: 0x40
	private readonly Dictionary<RealmMapMarker, Vector2> _screenPositions; //Field offset: 0x48
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"isInsideRectangle", "isInsideEllipse"})]
	private readonly Dictionary<RealmMapMarker, ValueTuple`2<Boolean, Boolean>> _targetZoneStates; //Field offset: 0x50
	private readonly Vector2 _leftDownBorder; //Field offset: 0x58
	private Vector2 _rightUpBorder; //Field offset: 0x60
	private bool _isInfoPanelOpened; //Field offset: 0x68

	public RealmMarkersPositionUpdater(RealmModel realmModel, RealmScreenView realmScreenView, RealmGridView realmGridView, RectTransform screenParent, RectTransform markersContainer, bool needUseInfoPanelAsBorder) { }

	private void ClearMarkers() { }

	private void InitializeMarker(RealmMapMarker marker) { }

	private Vector2 ParentNormalizedToScreenPosition(Vector2 parentNormalizedPosition) { }

	private void ResolveCollisions() { }

	private Vector2 ScreenToParentNormalizedPosition(Vector2 screenPosition) { }

	public override void Update() { }

	private void UpdateMarkerView(RealmMapMarker marker) { }

	private Vector2 WorldToScreenPosition(Vector3 worldPosition) { }

}

