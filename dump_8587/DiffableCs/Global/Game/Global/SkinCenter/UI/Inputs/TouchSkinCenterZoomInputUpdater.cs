namespace Game.Global.SkinCenter.UI.Inputs;

public class TouchSkinCenterZoomInputUpdater : IUpdater
{
	private readonly ZoomModel _zoomModel; //Field offset: 0x10
	private readonly CameraDragInputView _dragInputView; //Field offset: 0x18
	private bool _wasZooming; //Field offset: 0x20
	private float _wasFingersDistance; //Field offset: 0x24

	public TouchSkinCenterZoomInputUpdater(ZoomModel zoomModel, CameraDragInputView dragInputView) { }

	public override void Update() { }

}

