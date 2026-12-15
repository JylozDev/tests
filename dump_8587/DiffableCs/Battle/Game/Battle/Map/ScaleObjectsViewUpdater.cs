namespace Game.Battle.Map;

internal class ScaleObjectsViewUpdater : IUpdater
{
	private readonly RectTransform[] _scaleContentObjects; //Field offset: 0x10
	private readonly MapView _mapView; //Field offset: 0x18

	public ScaleObjectsViewUpdater(RectTransform[] scaleContentObjects, MapView mapView) { }

	public override void Update() { }

}

