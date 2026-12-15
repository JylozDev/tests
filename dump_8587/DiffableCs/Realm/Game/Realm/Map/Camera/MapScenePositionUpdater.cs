namespace Game.Realm.Map.Camera;

public class MapScenePositionUpdater : IUpdater
{
	private readonly PlayerPrefsModel _playerPrefsModel; //Field offset: 0x10
	private readonly MapCameraModel _mapCameraModel; //Field offset: 0x18
	private readonly MapCameraSettingsViewDescription _cameraSettings; //Field offset: 0x20

	public MapScenePositionUpdater(GlobalModel globalModel, MapCameraModel mapCameraModel, MapCameraSettingsViewDescription cameraSettings, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__3_0() { }

	private void Init() { }

	public override void Update() { }

}

