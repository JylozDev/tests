namespace Game.Battle.Map;

public class MapAreaCalculate
{
	private const float _cmpCustomMarkerFactor = 1,25; //Field offset: 0x0
	private const float _scaleFactor = 0,0625; //Field offset: 0x0
	private const float _maxDistance = 200; //Field offset: 0x0
	private const float _yOffset = 100; //Field offset: 0x0
	private readonly PlayerMapMarkModel _playerMapMarkModel; //Field offset: 0x10
	private readonly MapMarkersModel _mapMarkersModel; //Field offset: 0x18
	private readonly MapConfigModel _mapConfigModel; //Field offset: 0x20
	private readonly WorldWaterZonesClientModel _worldWaterZonesModel; //Field offset: 0x28
	private readonly ZoomLevelActions _zoomLevelActions; //Field offset: 0x30
	private readonly DeviceModel _deviceModel; //Field offset: 0x38
	private readonly LocationDescription _locationDescription; //Field offset: 0x40
	private readonly MapMarkerViewDescriptions _mapMarkerViewDescriptions; //Field offset: 0x48
	private readonly float _raycastYPos; //Field offset: 0x50
	private readonly float _groundNullLevelYPos; //Field offset: 0x54
	private readonly RaycastHit[] _raycastResult; //Field offset: 0x58
	private OrientedBoundingBox[] _waterZonesOrientedBoundingBoxesBuffer; //Field offset: 0x60

	public MapAreaCalculate(BattleModel battleModel, MapMarkerViewDescriptions mapMarkerViewDescriptions, DeviceModel deviceModel) { }

	private Vector3 CorrectWater(Vector3 point) { }

	public Vector3 CreateMarkerPoint(Vector3 position, Dimension dimension) { }

	private float GetScaleSqr(MapMarkerType markerType) { }

	private Span<OrientedBoundingBox> GetWaterZonesOrientedBoundingBoxesBuffer(int length) { }

	public bool IsClickOldMark(Vector2 pointPos) { }

	public bool TryGetBuilding(Vector2 pointPos, out IBuildingMapMarkerModel buildingMapMarkerModel) { }

	public bool TryGetMapInfoMarkerModel(Vector2 pointPos, out IMapMarkerModel mapInfoMarkerModel) { }

	public bool TryGetMarker(Vector2 pointPos, out IMapMarkerModel outMapMarkerModel) { }

}

