namespace Game.Global.Ui.Map;

public class ZoomToMapActionUpdater : IUpdater
{
	private const float _actionTime = 0,05; //Field offset: 0x0
	private readonly MapModel _mapModel; //Field offset: 0x10
	private readonly MapView _mapView; //Field offset: 0x18
	private ZoomToMapAction _action; //Field offset: 0x20
	private float _progress; //Field offset: 0x28
	private float _fromZoom; //Field offset: 0x2C
	private float _toZoom; //Field offset: 0x30

	public ZoomToMapActionUpdater(MapModel mapModel, MapView mapView) { }

	private void Process() { }

	private void Reject() { }

	private void Resolve() { }

	private void Start() { }

	public override void Update() { }

}

