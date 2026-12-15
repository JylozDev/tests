namespace Game.Global.UI.Map;

public class MapZoomSliderInputUpdater : IUpdater
{
	private readonly SliderView _view; //Field offset: 0x10
	private readonly MapModel _mapModel; //Field offset: 0x18
	private float _lastZoom; //Field offset: 0x20

	public MapZoomSliderInputUpdater(MapModel mapModel, SliderView view) { }

	public override void Update() { }

}

