namespace Game.Realm.Map.Camera;

public class MapCameraModelDragUpdater : IUpdater
{
	private readonly MapCameraModel _mapCameraModel; //Field offset: 0x10
	private readonly MapCameraLastScreenPositionModel _lastScreenPositionModel; //Field offset: 0x18
	private readonly CameraDragInputView _dragInputView; //Field offset: 0x20
	private readonly Camera _camera; //Field offset: 0x28
	private readonly MapCameraSettingsViewDescription _cameraSettings; //Field offset: 0x30
	private Vector3 _lastVelocity; //Field offset: 0x38

	public MapCameraModelDragUpdater(MapCameraModel mapCameraModel, MapCameraLastScreenPositionModel lastScreenPositionModel, CameraDragInputView dragInputView, Camera camera, MapCameraSettingsViewDescription cameraSettings) { }

	public override void Update() { }

}

