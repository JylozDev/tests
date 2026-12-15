namespace Game.Realm.Map.Camera;

public class MapCameraViewUpdater : IUpdater
{
	private readonly MapCameraModel _mapCameraModel; //Field offset: 0x10
	private readonly MapCameraView _mapCameraView; //Field offset: 0x18
	private readonly MapCameraSettingsViewDescription _cameraSettings; //Field offset: 0x20
	private readonly Camera _camera; //Field offset: 0x28

	public MapCameraViewUpdater(MapCameraModel mapCameraModel, MapCameraView mapCameraView, MapCameraSettingsViewDescription cameraSettings, Camera camera) { }

	private static float BorderLerp(float lookValue, float borderValue, float length) { }

	public override void Update() { }

	private void UpdateMap(float interpolatePosition, float interpolateDistance) { }

	private void UpdatePositionByBorder() { }

}

