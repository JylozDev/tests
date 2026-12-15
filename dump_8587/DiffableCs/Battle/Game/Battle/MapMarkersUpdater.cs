namespace Game.Battle;

public class MapMarkersUpdater : IUpdater
{
	private const float _eps = 0,001; //Field offset: 0x0
	private readonly MapConfigModel _mapConfigModel; //Field offset: 0x10
	private readonly MapMeshView _mapMeshView; //Field offset: 0x18
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x20
	private readonly UserColorViewDescriptions _userColorViewDescriptions; //Field offset: 0x28
	private readonly MapMarkersModel _mapMarkersModel; //Field offset: 0x30
	private readonly MapMarkerViewDescriptions _mapMarkerViewDescriptions; //Field offset: 0x38
	private readonly MarkerFadeByTimerViewDescription _markerFadeByTimerViewDescription; //Field offset: 0x40
	private readonly ColorPartyViewDescription _colorPartyViewDescription; //Field offset: 0x48
	private readonly INow _time; //Field offset: 0x50
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x58
	private readonly IComponentInstantiateContent<MapMarkerSelectionView> _selectionTemplate; //Field offset: 0x60
	private readonly float _sqrRange; //Field offset: 0x68
	private readonly float _sqrHeightCheckRange; //Field offset: 0x6C
	private readonly ZoomLevelActions _zoomLevelActions; //Field offset: 0x70
	private readonly MinimapRenderersModel _minimapRenderersModel; //Field offset: 0x78
	private readonly List<Renderer> _visibleRenderersForMap; //Field offset: 0x80
	private readonly HashSet<Renderer> _staticMarkerRenderers; //Field offset: 0x88
	private readonly List<Renderer> _visibleSubRenderersForMinimapOnCurrentMarker; //Field offset: 0x90
	private readonly float _fullmapScale; //Field offset: 0x98
	private readonly float _minimapScale; //Field offset: 0x9C
	private readonly float _iconScaleOnBorder; //Field offset: 0xA0
	private readonly bool _isKeyboardMouseDevice; //Field offset: 0xA4
	private float _cameraSize; //Field offset: 0xA8
	private Nullable<Boolean> _isMinimap; //Field offset: 0xAC
	private IDisposableContent<MapMarkerSelectionView> _activeSelection; //Field offset: 0xB0
	private IMapMarkerModel _selectedMarker; //Field offset: 0xB8
	private bool _isSelectedMarkerVisible; //Field offset: 0xC0
	private bool _newIsMinimap; //Field offset: 0xC1
	private MapConfigVariance _config; //Field offset: 0xC8
	private bool _mapChanged; //Field offset: 0xD0

	public MapMarkersUpdater(BattleModel battleModel, MapMeshView mapMeshView, BattleScreenContent battleScreenContent, UserColorViewDescriptions userColorViewDescriptions, DeviceModel deviceModel, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__31_0() { }

	private void AddMarkerUpdate() { }

	private bool AddRenderer(MapMarkerView view, bool stackOnBorder) { }

	private void CheckAndSetupCustomIconOnMinimapBorder(MapMarkerView view, IMapMarkerModel model, MapMarkerViewDescription viewDescription, bool stuckToBorder) { }

	public void ClearSelection() { }

	private ValueTuple<MapMarkerView, IDisposable> CreateMarker(IMapMarkerModel model, MapMarkerViewDescription viewDescription) { }

	private void DynamicMarkersUpdater() { }

	private Color GetColor(IMapMarkerModel model, MapMarkerViewDescription viewDescription) { }

	private ValueTuple<Boolean, Vector3> GetPos(Vector3 markerPosition, Vector3 centerPosition, Quaternion minimapRotation, Quaternion minimapInversedRotation) { }

	private Quaternion GetTurningRotation(float angle) { }

	private static float InverseLerp(float a, float b, float value) { }

	private bool IsManualRotation(bool isManualRotation) { }

	private bool IsOutOfViewport(Vector2 position, out Vector2 borderPos) { }

	private void RemoveMarkerUpdate() { }

	private void RemoveMarkerView(MapMarkerView view, IDisposable content) { }

	private void ScaleMarkerUpdate(MapMarkerView view, MapMarkerViewDescription viewDescription, bool forceUpdate = false) { }

	private void StaticMarkerUpdater() { }

	private void TimerAlphaUpdate(TimerAlphaMapMarkerModel model, MapMarkerView view, MapMarkerViewDescription viewDescription) { }

	public override void Update() { }

	private bool UpdateFarMarker(MapMarkerView view, IMapMarkerModel model, MapMarkerViewDescription markerViewDescription, Vector3 position, Quaternion minimapRotation, Quaternion minimapInversedRotation, Vector3 minimapPosition, bool isThisMarkerSelected) { }

	private void UpdateHeightMarker(IMapMarkerModel model, MapMarkerView view, bool isVisible) { }

	private void UpdateMarkerSelection() { }

	private void UpdateMarkerVisibility(IMapMarkerModel mapMarkerModel, MapMarkerView mapMarkerView, MapMarkerViewDescription mapMarkerViewDescription) { }

	private void UpdateRotation(MapMarkerView view, MapMarkerViewDescription viewDescription) { }

	private void UpdateSelectionTransform(MapMarkerViewData viewData) { }

}

