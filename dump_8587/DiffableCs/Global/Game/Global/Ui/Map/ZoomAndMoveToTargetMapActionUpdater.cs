namespace Game.Global.Ui.Map;

public class ZoomAndMoveToTargetMapActionUpdater : IUpdater
{
	private readonly MapModel _mapModel; //Field offset: 0x10
	private readonly MapView _mapView; //Field offset: 0x18
	private ZoomAndMoveToTargetMapAction _action; //Field offset: 0x20
	private Vector2 _fromPosition; //Field offset: 0x28
	private Vector2 _toPosition; //Field offset: 0x30
	private float _fromZoom; //Field offset: 0x38
	private float _toZoom; //Field offset: 0x3C
	private float _progress; //Field offset: 0x40

	public ZoomAndMoveToTargetMapActionUpdater(MapModel mapModel, MapView mapView) { }

	private void Process() { }

	private void Reject() { }

	private void Resolve() { }

	private void Start() { }

	public override void Update() { }

}

