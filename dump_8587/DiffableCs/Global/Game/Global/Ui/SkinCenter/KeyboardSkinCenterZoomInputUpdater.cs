namespace Game.Global.UI.SkinCenter;

public class KeyboardSkinCenterZoomInputUpdater : IUpdater
{
	private readonly ZoomModel _zoomModel; //Field offset: 0x10
	private readonly BattleActions _inputActions; //Field offset: 0x18
	private readonly CameraHoverInputView _cameraHoverInputView; //Field offset: 0x20

	public KeyboardSkinCenterZoomInputUpdater(ZoomModel zoomModel, BattleActions inputActions, CameraHoverInputView cameraHoverInputView) { }

	public override void Update() { }

}

