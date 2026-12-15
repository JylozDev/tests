namespace Game.Realm.Map.Camera;

public class KeyboardMapCameraModelZoomUpdater : IUpdater
{
	private readonly MapCameraModel _mapCameraModel; //Field offset: 0x10
	private readonly CameraHoverInputView _hoverInputView; //Field offset: 0x18
	private readonly BattleActions _inputActions; //Field offset: 0x20
	private readonly MapCameraSettingsViewDescription _cameraSettings; //Field offset: 0x28

	public KeyboardMapCameraModelZoomUpdater(MapCameraModel mapCameraModel, CameraHoverInputView hoverInputView, BattleActions inputActions, MapCameraSettingsViewDescription cameraSettings) { }

	public override void Update() { }

}

