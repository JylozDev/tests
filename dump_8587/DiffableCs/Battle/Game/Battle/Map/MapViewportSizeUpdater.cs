namespace Game.Battle.Map;

internal class MapViewportSizeUpdater : IUpdater
{
	private readonly Vector2 _mapSize; //Field offset: 0x10
	private readonly Vector2 _visualMargin; //Field offset: 0x18
	private readonly MapView _mapView; //Field offset: 0x20
	private readonly RectTransform _container; //Field offset: 0x28
	private Vector2 _wasViewportSize; //Field offset: 0x30

	public MapViewportSizeUpdater(Vector2 mapSize, Vector2 visualMargin, MapView mapView, RectTransform container) { }

	public override void Update() { }

}

