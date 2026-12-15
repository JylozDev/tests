namespace Game.Global.SkinCenter.Scene;

public class SkinCenterRotationInputUpdater : IUpdater
{
	private readonly CameraClickInputView _clickInputView; //Field offset: 0x10
	private readonly CameraDragInputView _dragInputView; //Field offset: 0x18
	private readonly SceneRotationInputModel _sceneRotationInputModel; //Field offset: 0x20
	private bool _wasDragged; //Field offset: 0x28
	private Vector2 _lastDragPosition; //Field offset: 0x2C
	private Vector2 _lastDelta; //Field offset: 0x34

	public SkinCenterRotationInputUpdater(CameraClickInputView clickInputView, CameraDragInputView dragInputView, SceneRotationInputModel sceneRotationInputModel) { }

	public override void Update() { }

}

