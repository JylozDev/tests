namespace Game.Global.UI.Map;

public class MapViewUpdater : IUpdater
{
	private const float _tollerance = 0,001; //Field offset: 0x0
	private readonly MapModel _mapModel; //Field offset: 0x10
	private readonly MapView _mapView; //Field offset: 0x18
	private readonly float _minZoomSize; //Field offset: 0x20
	private readonly float _maxZoomSize; //Field offset: 0x24
	private float _wasZoom; //Field offset: 0x28
	private bool _wasInputLocked; //Field offset: 0x2C

	public MapViewUpdater(MapModel mapModel, MapView mapView, float minZoomSize, float maxZoomSize) { }

	public override void Update() { }

	private void UpdateViewByInputLock() { }

	private void UpdateViewByZoom() { }

}

