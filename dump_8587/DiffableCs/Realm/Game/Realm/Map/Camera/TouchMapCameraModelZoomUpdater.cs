namespace Game.Realm.Map.Camera;

public class TouchMapCameraModelZoomUpdater : IUpdater
{
	private readonly MapCameraModel _mapCameraModel; //Field offset: 0x10
	private readonly MapCameraLastScreenPositionModel _lastScreenPositionModel; //Field offset: 0x18
	private readonly CameraDragInputView _dragInputView; //Field offset: 0x20
	private readonly MapCameraSettingsViewDescription _cameraSettings; //Field offset: 0x28
	private bool _wasZooming; //Field offset: 0x30
	private float _wasFingersDistance; //Field offset: 0x34

	public TouchMapCameraModelZoomUpdater(MapCameraModel mapCameraModel, MapCameraLastScreenPositionModel lastScreenPositionModel, CameraDragInputView dragInputView, MapCameraSettingsViewDescription cameraSettings) { }

	public override void Update() { }

}

