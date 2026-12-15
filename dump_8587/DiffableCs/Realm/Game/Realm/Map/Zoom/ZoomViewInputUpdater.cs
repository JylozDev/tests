namespace Game.Realm.Map.Zoom;

public class ZoomViewInputUpdater : IUpdater
{
	private readonly MapCameraModel _mapCameraModel; //Field offset: 0x10
	private readonly CameraDragInputView _dragInputView; //Field offset: 0x18
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x20
	private readonly RealmZoomView _zoomView; //Field offset: 0x28
	private readonly MapCameraSettingsViewDescription _cameraSettings; //Field offset: 0x30
	private float _wasValue; //Field offset: 0x38

	public ZoomViewInputUpdater(MapCameraModel mapCameraModel, CameraDragInputView dragInputView, GlobalUISoundModel uiSoundModel, RealmZoomView zoomView, MapCameraSettingsViewDescription cameraSettings) { }

	public override void Update() { }

}

